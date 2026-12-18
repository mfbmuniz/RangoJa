using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IPaymentService
{
    Task<IReadOnlyList<PaymentProviderResponse>> GetProvidersAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PaymentProviderResponse>> GetAvailableProvidersAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaymentResponse?> GetPaymentAsync(
        long orderId,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaymentResponse> ProcessAsync(
        long orderId,
        ProcessPaymentRequest request,
        long callerUserId,
        CancellationToken cancellationToken);
}
