using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Core.Interfaces.Repositories;

namespace RangoJa.Core.Services;

public sealed class OrderService : IOrderService
{
    private readonly IOrderRepository _orders;
    private readonly IRestaurantAccessRepository _access;

    public OrderService(IOrderRepository orders, IRestaurantAccessRepository access)
    {
        _orders = orders;
        _access = access;
    }
    public Task<OrderDetailsResponse> CreateAsync(
        CreateOrderRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public async Task<OrderDetailsResponse> GetByIdAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var order = await _orders.GetDetailsAsync(orderId, cancellationToken);
        if (order is null)
        {
            throw new KeyNotFoundException($"Pedido {orderId} não encontrado.");
        }

        if (order.Order.UserId != callerUserId &&
            !await _access.CanManageAsync(
                order.Order.RestaurantId, callerUserId, cancellationToken))
        {
            throw new UnauthorizedAccessException("Acesso não autorizado ao pedido.");
        }

        return order;
    }

    public async Task<PaginatedResponse<OrderResponse>> GetMineAsync(
        OrderFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return await _orders.SearchAsync(
            filter, callerUserId, null, false, cancellationToken);
    }

    public async Task<PaginatedResponse<OrderResponse>> GetMyHistoryAsync(
        OrderFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return await _orders.SearchAsync(
            filter, callerUserId, null, true, cancellationToken);
    }

    public async Task<PaginatedResponse<OrderResponse>> GetRestaurantOrdersAsync(
        long restaurantId,
        OrderFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, cancellationToken);
        return await _orders.SearchAsync(
            filter, null, restaurantId, false, cancellationToken);
    }

    public async Task<PaginatedResponse<OrderResponse>> GetRestaurantHistoryAsync(
        long restaurantId,
        OrderFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await RequireRestaurantAccessAsync(restaurantId, callerUserId, cancellationToken);
        return await _orders.SearchAsync(
            filter, null, restaurantId, true, cancellationToken);
    }

    public Task<OrderAvailableActionsResponse> GetAvailableActionsAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    public Task<OrderEstimateResponse> EstimateAsync(
        OrderEstimateRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private async Task RequireRestaurantAccessAsync(
        long restaurantId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        if (!await _access.CanManageAsync(restaurantId, callerUserId, cancellationToken))
        {
            throw new UnauthorizedAccessException("Acesso não autorizado aos pedidos do restaurante.");
        }
    }
}
