using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Services;

public interface IAccountService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<(UserResponse? User, string? Error)> RegisterAsync(CreateUserRequest request, bool isAdmin = false);
    Task<string?> CreateRecoveryTokenAsync(string email);
    Task<bool> ResetPasswordAsync(ResetPasswordRequest request);
    Task<IReadOnlyList<UserResponse>> GetUsersAsync();
    Task<UserResponse?> GetUserAsync(long id);
    Task<(UserResponse? User, string? Error)> UpdateUserAsync(long id, UpdateUserRequest request, bool isAdmin);
    Task<bool> DeleteUserAsync(long id);
    Task<string?> AssignRoleAsync(long userId, string role);
    Task SendRecoveryEmailAsync(string email, string token);

}
