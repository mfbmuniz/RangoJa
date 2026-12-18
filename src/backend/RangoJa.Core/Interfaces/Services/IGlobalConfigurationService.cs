using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IGlobalConfigurationService
{
    Task<GlobalConfigurationResponse> GetAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<GlobalConfigurationResponse> UpdateAsync(
        UpdateGlobalConfigurationRequest request,
        long callerUserId,
        CancellationToken cancellationToken);
}
