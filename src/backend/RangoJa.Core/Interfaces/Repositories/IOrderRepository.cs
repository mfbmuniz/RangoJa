using RangoJa.Domain.Entities;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<PaginatedResponse<OrderResponse>> SearchAsync(
        OrderFilterRequest filter,
        long? userId,
        long? restaurantId,
        bool history,
        CancellationToken cancellationToken);

    Task<OrderDetailsResponse?> GetDetailsAsync(long orderId, CancellationToken cancellationToken);

}
