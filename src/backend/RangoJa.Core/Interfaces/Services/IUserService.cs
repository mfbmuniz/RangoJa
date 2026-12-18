using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Services;

public interface IUserService
{
    Task<AuthenticatedUserResponse> GetCurrentAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<UserResponse> UpdateProfileAsync(
        UpdateProfileRequest request,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<PaginatedResponse<UserSummaryResponse>> SearchAsync(
        UserFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<RoleResponse>> GetRolesAsync(
        long callerUserId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PermissionResponse>> GetPermissionsAsync(
        long callerUserId,
        CancellationToken cancellationToken);
}
