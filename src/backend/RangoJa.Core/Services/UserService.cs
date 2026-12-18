using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.Core.Services;

public sealed class UserService : IUserService
{
    private readonly IAccountService _accountService;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IPermissionRoleRepository _permissionRoleRepository;
    private readonly IUserRepository _userRepository;

    public UserService(
        IAccountService accountService,
        IUserRoleRepository userRoleRepository,
        IPermissionRoleRepository permissionRoleRepository,
        IUserRepository userRepository)
    {
        _accountService = accountService;
        _userRoleRepository = userRoleRepository;
        _permissionRoleRepository = permissionRoleRepository;
        _userRepository = userRepository;
    }

    public async Task<AuthenticatedUserResponse> GetCurrentAsync(
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var profileTask = _accountService.GetUserAsync(callerUserId);
        var rolesTask = GetRolesAsync(callerUserId, cancellationToken);

        await Task.WhenAll(profileTask, rolesTask);

        var profile = await profileTask;
        if (profile is null)
        {
            throw new KeyNotFoundException(
                $"Usuário {callerUserId} não foi encontrado.");
        }

        var roles = await rolesTask;
        var permissions = await GetPermissionsByRoleAsync(
            roles,
            cancellationToken);

        return new AuthenticatedUserResponse
        {
            Profile = profile,
            Roles = roles
                .Select(role => role.Name)
                .ToList(),
            Permissions = permissions
                .Select(permission => permission.Name)
                .ToList()
        };
    }

    public async Task<UserResponse> UpdateProfileAsync(
        UpdateProfileRequest request,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(
            callerUserId, cancellationToken: cancellationToken);
        if (user is null)
            throw new KeyNotFoundException("Usuário não encontrado.");

        var result = await _accountService.UpdateUserAsync(
            callerUserId,
            new UpdateUserRequest
            {
                Name = request.Name,
                Email = request.Email,
                Description = request.Description,
                Addresses = request.Addresses,
                Phones = request.Phones,
                UserStatus = user.UserStatus
            },
            false);
        return result.User ?? throw new ArgumentException(
            result.Error ?? "Não foi possível atualizar o perfil.");
    }

    public Task<PaginatedResponse<UserSummaryResponse>> SearchAsync(
        UserFilterRequest filter,
        long callerUserId,
        CancellationToken cancellationToken)
    {
        return _userRepository.SearchAsync(filter, cancellationToken);
    }

    public Task<IReadOnlyList<RoleResponse>> GetRolesAsync( long callerUserId,CancellationToken cancellationToken)
    {
        try
        {
            var roles = _userRoleRepository.GetUserRolesAsync(callerUserId, cancellationToken);
            return roles;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetRolesAsync: {ex.Message}"); Console.WriteLine(ex.ToString());
            throw;
        }
    }

    public Task<IReadOnlyList<PermissionResponse>> GetPermissionsAsync(long callerUserId,CancellationToken cancellationToken)
    {
        try
        {
            var roles = GetRolesAsync(callerUserId, cancellationToken);
            var permissions = GetPermissionsByRoleAsync(roles.Result, cancellationToken);
            return permissions;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetPermissionsAsync: {ex.Message}"); Console.WriteLine(ex.ToString());
            throw;
        }
    }

    public Task<IReadOnlyList<PermissionResponse>> GetPermissionsByRoleAsync(IReadOnlyList<RoleResponse> roles, CancellationToken cancellationToken)
    {
        try
        {
            var permissions = _permissionRoleRepository.GetPermissionsByRoleListAsync(roles, cancellationToken);
            return permissions;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetPermissionsByRoleAsync: {ex.Message}"); Console.WriteLine(ex.ToString());
            throw;
        }
    }
}
