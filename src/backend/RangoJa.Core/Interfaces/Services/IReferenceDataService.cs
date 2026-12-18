using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IReferenceDataService
{
    Task<IReadOnlyList<CategoryResponse>> GetCategoriesAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<EnumOptionResponse>> GetMeasurementUnitsAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<EnumOptionResponse>> GetMenuItemTypesAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<OrderStatusResponse>> GetOrderStatusesAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<EnumOptionResponse>> GetPaymentStatusesAsync(
        long callerUserId,
        CancellationToken cancellationToken);
}
