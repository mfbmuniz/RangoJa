using RangoJa.Domain.Entities;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IRestaurantInventoryRepository : IRepository<RestaurantInventory>
{
    Task<PaginatedResponse<RestaurantInventoryResponse>> SearchAsync(
        long restaurantId,
        RestaurantInventoryFilterRequest filter,
        CancellationToken cancellationToken);

    Task<bool> HasMenuLinksAsync(long inventoryId, CancellationToken cancellationToken);
}
