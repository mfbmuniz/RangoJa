using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Services;

public sealed class RestaurantService(
    IRestaurantRepository restaurants,
    IAddressService addresses,
    IPhoneService phones,
    IContactLinks links,
    IUnitOfWork work) : IRestaurantService
{
    private static RestaurantResponse Map(Restaurant x)
    {
        return new()
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            RestaurantStatus = x.RestaurantStatus,
            CreatedAt = x.CreatedAt,
            ModifiedAt = x.ModifiedAt,
            DeletedAt = x.DeletedAt
        };
    }

    public async Task<IReadOnlyList<RestaurantResponse>> GetAllAsync()
    {
        var result = new List<RestaurantResponse>();
        foreach (var x in await restaurants.GetAllAsync())
        {
            result.Add((await GetAsync(x.Id))!);
        }

        return result;
    }

    public async Task<RestaurantResponse?> GetAsync(long id)
    {
        var x = await restaurants.GetByIdAsync(id);
        if (x is null)
        {
            return null;
        }

        var response = Map(x);
        (response.Addresses, response.Phones) = await links.ReadAsync(id, true);
        return response;
    }

    public Task<long> CreateAsync(CreateRestaurantRequest request)
    {
        return work.ExecuteAsync(async () =>
        {
            if (request.Addresses is not { Count: > 0 } || request.Phones is not { Count: > 0 })
            {
                throw new ArgumentException("Restaurante exige endereço e telefone.");
            }

            if (!Enum.IsDefined(request.RestaurantStatus))
            {
                throw new ArgumentException("Status inválido.");
            }

            var a = await addresses.ResolveAsync(request.Addresses);
            var p = await phones.ResolveAsync(request.Phones);
            var restaurant = new Restaurant

            {
                Name = request.Name.Trim(),
                Description = request.Description,
                RestaurantStatus = request.RestaurantStatus
            };
            restaurants.Insert(restaurant);
            await work.SaveAsync();
            await links.SetRestaurantAsync(restaurant.Id, a, p);
            return restaurant.Id;
        });
    }

    public async Task<bool> UpdateAsync(long id, UpdateRestaurantRequest request)
    {
        var restaurant = await restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        return await work.ExecuteAsync(async () =>
        {
            if (request.Addresses is { Count: 0 } || request.Phones is { Count: 0 })
            {
                throw new ArgumentException("Restaurante exige endereço e telefone.");
            }

            if (!Enum.IsDefined(request.RestaurantStatus))
            {
                throw new ArgumentException("Status inválido.");
            }

            var a = request.Addresses is null ? null : await addresses.ResolveAsync(request.Addresses);
            var p = request.Phones is null ? null : await phones.ResolveAsync(request.Phones);
            restaurant.Name = request.Name.Trim();
            restaurant.Description = request.Description;
            restaurant.RestaurantStatus = request.RestaurantStatus;
            restaurants.Update(restaurant);
            await work.SaveAsync();
            await links.SetRestaurantAsync(id, a, p);
            return true;
        });
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var restaurant = await restaurants.GetByIdAsync(id);
        if (restaurant is null)
        {
            return false;
        }

        restaurants.SoftDelete(restaurant);
        await work.SaveAsync();
        return true;
    }

    public Task<PaginatedResponse<RestaurantResponse>> GetAvailableAsync(
        RestaurantFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<PaginatedResponse<RestaurantResponse>> GetMineAsync(
        RestaurantFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<RestaurantOwnerResponse>> GetOwnersAsync(
        long restaurantId,
        PaginationRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RestaurantOwnerDetailsResponse> GetOwnerAsync(
        long restaurantId,
        long userId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RestaurantOwnerResponse> AssignOwnerAsync(
        long restaurantId,
        AssignRestaurantOwnerRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<IReadOnlyList<RestaurantEmployeeResponse>> GetEmployeesAsync(
        long restaurantId,
        PaginationRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RestaurantEmployeeDetailsResponse> GetEmployeeAsync(
        long restaurantId,
        long userId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RestaurantEmployeeResponse> AssignEmployeeAsync(
        long restaurantId,
        AssignRestaurantEmployeeRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RestaurantEmployeeDetailsResponse> CreateEmployeeAsync(
        long restaurantId,
        CreateRestaurantEmployeeUserRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<RestaurantEmployeeDetailsResponse> UpdateEmployeeAsync(
        long restaurantId,
        long userId,
        UpdateRestaurantEmployeeRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
