using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Services;

public sealed class PaymentService : IPaymentService
{
    private readonly IPaymentProviderRepository _providers;
    private readonly IPaymentRepository _payments;
    private readonly IOrderRepository _orders;
    private readonly IRestaurantAccessRepository _access;

    public PaymentService(
        IPaymentProviderRepository providers,
        IPaymentRepository payments,
        IOrderRepository orders,
        IRestaurantAccessRepository access)
    {
        _providers = providers;
        _payments = payments;
        _orders = orders;
        _access = access;
    }

    public async Task<IReadOnlyList<PaymentProviderResponse>> GetProvidersAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var providers = await _providers.GetAllAsync(cancellationToken: cancellationToken);
        return providers.Select(MapProvider).ToList();
    }

    public async Task<IReadOnlyList<PaymentProviderResponse>> GetAvailableProvidersAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await GetAuthorizedOrderAsync(orderId, callerUserId, cancellationToken);
        return await GetProvidersAsync(callerUserId, cancellationToken);
    }

    public async Task<PaymentResponse?> GetPaymentAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        await GetAuthorizedOrderAsync(orderId, callerUserId, cancellationToken);
        var payments = await _payments.GetAllAsync(cancellationToken: cancellationToken);
        var payment = payments.FirstOrDefault(item => item.OrderId == orderId);
        return payment is null ? null : MapPayment(payment);
    }

    public Task<PaymentResponse> ProcessAsync(
        long orderId,
        ProcessPaymentRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }

    private async Task<Order> GetAuthorizedOrderAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var order = await _orders.GetByIdAsync(orderId, cancellationToken: cancellationToken);
        if (order is null)
        {
            throw new KeyNotFoundException($"Pedido {orderId} não encontrado.");
        }

        if (order.UserId != callerUserId &&
            !await _access.CanManageAsync(order.RestaurantId, callerUserId, cancellationToken))
        {
            throw new UnauthorizedAccessException("Acesso não autorizado ao pagamento.");
        }

        return order;
    }

    private static PaymentProviderResponse MapProvider(PaymentProvider provider)
    {
        return new PaymentProviderResponse
        {
            Id = provider.Id,
            Name = provider.Name,
            Description = provider.Description,
            CreatedAt = provider.CreatedAt,
            ModifiedAt = provider.ModifiedAt,
            DeletedAt = provider.DeletedAt
        };
    }

    private static PaymentResponse MapPayment(Payment payment)
    {
        return new PaymentResponse
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            PaymentProviderId = payment.PaymentProviderId,
            AntiFraudAnalysisId = payment.AntiFraudAnalysisId,
            PaymentReceiptId = payment.PaymentReceiptId,
            Value = payment.Value,
            PaymentDate = payment.PaymentDate,
            Status = payment.Status,
            Observations = payment.Observations,
            Description = payment.Description,
            CreatedAt = payment.CreatedAt,
            ModifiedAt = payment.ModifiedAt,
            DeletedAt = payment.DeletedAt
        };
    }
}
