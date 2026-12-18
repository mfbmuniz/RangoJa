using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IRestaurantInventoryService
{
    Task<PaginatedResponse<RestaurantInventoryResponse>> GetInventoryItemsAsync(
        long restaurantId,
        RestaurantInventoryFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantInventoryResponse> GetRestaurantInventoryAsync(
        long restaurantId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantInventoryResponse> CreateRestaurantInventoryAsync(
        long restaurantId,
        CreateRestaurantInventoryRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<RestaurantInventoryResponse> UpdateRestaurantInventoryAsync(
        long restaurantId,
        long id,
        UpdateRestaurantInventoryRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task DeleteRestaurantInventoryAsync(
        long restaurantId,
        long id,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<RestaurantInventoryResponse>> GetAvailableMenuItemsAsync(
        long restaurantId,
        RestaurantInventoryFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);
}
