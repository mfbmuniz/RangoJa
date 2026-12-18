using RangoJa.Domain.Entities;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IRestaurantMenuRepository : IRepository<RestaurantMenu>
{
    Task<PaginatedResponse<RestaurantMenuResponse>> SearchAsync(
        long restaurantId,
        RestaurantMenuFilterRequest filter,
        CancellationToken cancellationToken);

    Task<RestaurantMenu?> GetActiveAsync(long restaurantId, CancellationToken cancellationToken);
}
