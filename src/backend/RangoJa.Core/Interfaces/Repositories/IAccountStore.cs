using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Repositories;

// Operações de persistência e Identity necessárias aos casos de uso de conta.
public interface IAccountStore
{
    Task<User?> FindByEmailAsync(string email);
    Task<User?> FindByIdAsync(long id);
    Task<IReadOnlyList<User>> GetUsersAsync();
    Task<IReadOnlyList<string>> GetRolesAsync(long userId);
    Task<bool> CheckPasswordAsync(User user, string password);
    Task<string?> CreateWithClientRoleAsync(User user, string password);
    Task<string?> UpdateAsync(User user);
    Task<bool> DeleteAsync(User user);
    Task<string?> AssignRoleAsync(long userId, string role);
    Task SaveRecoveryTokenAsync(UserToken token);
    Task<bool> ResetPasswordAsync(User user, string tokenHash, string newPassword, DateTime now);
}
