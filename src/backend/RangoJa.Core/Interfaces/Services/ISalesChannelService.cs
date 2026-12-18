using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface ISalesChannelService
{
    Task<IReadOnlyList<SalesChannelResponse>> GetAllAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<SalesChannelResponse>> GetAvailableAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<SalesChannelResponse> GetByIdAsync(
        long id,
        long callerUserId,
        CancellationToken cancellationToken);
}
