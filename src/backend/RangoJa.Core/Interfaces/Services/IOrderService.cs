using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IOrderService
{
    Task<OrderDetailsResponse> CreateAsync(
        CreateOrderRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<OrderDetailsResponse> GetByIdAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<OrderResponse>> GetMineAsync(
        OrderFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<OrderResponse>> GetMyHistoryAsync(
        OrderFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<OrderResponse>> GetRestaurantOrdersAsync(
        long restaurantId,
        OrderFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<OrderResponse>> GetRestaurantHistoryAsync(
        long restaurantId,
        OrderFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<OrderAvailableActionsResponse> GetAvailableActionsAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<OrderEstimateResponse> EstimateAsync(
        OrderEstimateRequest request,
        long callerUserId,
        CancellationToken cancellationToken);
}
