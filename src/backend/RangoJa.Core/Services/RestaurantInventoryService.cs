using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;
using RangoJa.Domain.Enums;

namespace RangoJa.Core.Services;

public sealed class RestaurantInventoryService : IRestaurantInventoryService
{
    private readonly IRestaurantInventoryRepository _inventory;
    private readonly IRestaurantRepository _restaurants;
    private readonly IRestaurantAccessRepository _access;
    private readonly IUnitOfWork _work;

    public RestaurantInventoryService(
        IRestaurantInventoryRepository inventory,
        IRestaurantRepository restaurants,
        IRestaurantAccessRepository access,
        IUnitOfWork work)
    {
        _inventory = inventory;
        _restaurants = restaurants;
        _access = access;
        _work = work;
    }

    public async Task<PaginatedResponse<RestaurantInventoryResponse>> GetInventoryItemsAsync(
        long restaurantId, RestaurantInventoryFilterRequest filter, long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, false, cancellationToken);
        return await _inventory.SearchAsync(restaurantId, filter, cancellationToken);
    }

    public async Task<RestaurantInventoryResponse> GetRestaurantInventoryAsync(
        long restaurantId, long id, long callerUserId, CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, false, cancellationToken);
        return Map(await GetItemAsync(restaurantId, id, cancellationToken));
    }

    public async Task<RestaurantInventoryResponse> CreateRestaurantInventoryAsync(
        long restaurantId, CreateRestaurantInventoryRequest request, long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, true, cancellationToken);
        Validate(request.Name, request.CurrentQuantity, request.MinimumQuantity,
            request.MeasurementUnit);

        var item = new RestaurantInventory
        {
            RestaurantId = restaurantId,
            Name = request.Name.Trim(),
            Description = request.Description,
            CurrentQuantity = request.CurrentQuantity,
            MinimumQuantity = request.MinimumQuantity,
            ReservedQuantity = 0,
            MeasurementUnit = request.MeasurementUnit
        };

        _inventory.Insert(item);
        await _work.SaveAsync();
        return Map(item);
    }

    public async Task<RestaurantInventoryResponse> UpdateRestaurantInventoryAsync(
        long restaurantId, long id, UpdateRestaurantInventoryRequest request,
        long callerUserId, CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, false, cancellationToken);
        var item = await GetItemAsync(restaurantId, id, cancellationToken);
        Validate(request.Name, request.CurrentQuantity, request.MinimumQuantity,
            request.MeasurementUnit);

        if (request.CurrentQuantity < item.ReservedQuantity)
        {
            throw new ArgumentException(
                "A quantidade disponível não pode ser menor que a quantidade reservada.");
        }

        item.Name = request.Name.Trim();
        item.Description = request.Description;
        item.CurrentQuantity = request.CurrentQuantity;
        item.MinimumQuantity = request.MinimumQuantity;
        item.MeasurementUnit = request.MeasurementUnit;
        _inventory.Update(item);
        await _work.SaveAsync();
        return Map(item);
    }

    public async Task DeleteRestaurantInventoryAsync(
        long restaurantId, long id, long callerUserId, CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, true, cancellationToken);
        var item = await GetItemAsync(restaurantId, id, cancellationToken);

        if (item.ReservedQuantity > 0 ||
            await _inventory.HasMenuLinksAsync(id, cancellationToken))
        {
            throw new InvalidOperationException(
                "O estoque possui reservas ou vínculos ativos com itens de cardápio.");
        }

        _inventory.SoftDelete(item);
        await _work.SaveAsync();
    }

    public async Task<IReadOnlyList<RestaurantInventoryResponse>> GetAvailableMenuItemsAsync(
        long restaurantId, RestaurantInventoryFilterRequest filter, long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireAccessAsync(restaurantId, callerUserId, false, cancellationToken);
        var result = await _inventory.SearchAsync(restaurantId, filter, cancellationToken);
        return result.Items;
    }

    private async Task RequireAccessAsync(
        long restaurantId, long callerUserId, bool ownerOnly,
        CancellationToken cancellationToken)
    {
        if (await _restaurants.GetByIdAsync(
            restaurantId, cancellationToken: cancellationToken) is null)
        {
            throw new KeyNotFoundException($"Restaurante {restaurantId} não encontrado.");
        }

        var allowed = ownerOnly
            ? await _access.IsAdministratorAsync(callerUserId, cancellationToken) ||
              await _access.IsOwnerAsync(restaurantId, callerUserId, cancellationToken)
            : await _access.CanManageAsync(restaurantId, callerUserId, cancellationToken);

        if (!allowed)
        {
            throw new UnauthorizedAccessException("Acesso não autorizado ao restaurante.");
        }
    }

    private async Task<RestaurantInventory> GetItemAsync(
        long restaurantId, long id, CancellationToken cancellationToken)
    {
        var item = await _inventory.GetByIdAsync(id, cancellationToken: cancellationToken);
        if (item is null || item.RestaurantId != restaurantId)
        {
            throw new KeyNotFoundException($"Item de estoque {id} não encontrado.");
        }

        return item;
    }

    private static void Validate(
        string name, decimal currentQuantity, decimal minimumQuantity, MeasurementUnit unit)
    {
        if (string.IsNullOrWhiteSpace(name) || currentQuantity < 0 || minimumQuantity < 0 ||
            !Enum.IsDefined(unit))
        {
            throw new ArgumentException("Dados de estoque inválidos.");
        }
    }

    private static RestaurantInventoryResponse Map(RestaurantInventory item)
    {
        return new RestaurantInventoryResponse
        {
            Id = item.Id,
            RestaurantId = item.RestaurantId,
            Name = item.Name,
            Description = item.Description,
            CurrentQuantity = item.CurrentQuantity,
            MinimumQuantity = item.MinimumQuantity,
            ReservedQuantity = item.ReservedQuantity,
            MeasurementUnit = item.MeasurementUnit,
            CreatedAt = item.CreatedAt,
            ModifiedAt = item.ModifiedAt,
            DeletedAt = item.DeletedAt
        };
    }
}
