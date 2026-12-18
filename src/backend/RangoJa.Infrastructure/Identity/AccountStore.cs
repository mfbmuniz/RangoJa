using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Domain.Enums;
using RangoJa.Infrastructure.Persistence.Database;
using System.Data;

namespace RangoJa.Infrastructure.Identity;

public sealed class AccountStore(UserManager<User> users, RangoJaDbContext db) : IAccountStore
{
    public Task<User?> FindByEmailAsync(string email)
    {
        return users.FindByEmailAsync(email);
    }

    public Task<User?> FindByIdAsync(long id)
    {
        return users.FindByIdAsync(id.ToString());
    }

    public async Task<IReadOnlyList<User>> GetUsersAsync()
    {
        return await db.Users.AsNoTracking().ToListAsync();
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(long userId)
    {
        return await db.UserRoles.Where(x => x.UserId == userId).Select(x => x.Role.Name).ToListAsync();
    }

    public Task<bool> CheckPasswordAsync(User user, string password)
    {
        return users.CheckPasswordAsync(user, password);
    }

    public async Task<string?> CreateWithClientRoleAsync(User user, string password)
    {
        var role = await db.Roles.FirstOrDefaultAsync(x => x.Name == "CLIENT");
        if (role is null)
        {
            return "Role CLIENT não encontrada.";
        }

        var result = await users.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return DescribeErrors(result);
        }

        db.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = role.Id
        });
        await db.SaveChangesAsync();
        return null;
    }

    public async Task<string?> UpdateAsync(User user)
    {
        var result = await users.UpdateAsync(user);
        return result.Succeeded ? null : DescribeErrors(result);
    }

    public async Task<bool> DeleteAsync(User user)
    {
        return (await users.DeleteAsync(user)).Succeeded;
    }

    public async Task<string?> AssignRoleAsync(long userId, string role)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Id == userId);
        var entity = await db.Roles.FirstOrDefaultAsync(x => x.Name == role.Trim().ToUpperInvariant());
        if (user is null || entity is null)
        {
            return "Usuário ou role não encontrado.";
        }

        if (!await db.UserRoles.AnyAsync(x => x.UserId == userId && x.RoleId == entity.Id))
        {
            db.UserRoles.Add(new UserRole
            {
                UserId = userId,
                RoleId = entity.Id
            });
            await db.SaveChangesAsync();
        }

        return null;
    }

    public async Task SaveRecoveryTokenAsync(UserToken token)
    {
        db.UserTokens.Add(token);
        await db.SaveChangesAsync();
    }

    public async Task<bool> ResetPasswordAsync(User user, string tokenHash, string newPassword, DateTime now)
    {
        foreach (var validator in users.PasswordValidators)
        {
            if (!(await validator.ValidateAsync(users, user, newPassword)).Succeeded)
            {
                return false;
            }
        }

        await using var transaction = await db.Database.BeginTransactionAsync();
        var updated = await db.UserTokens.Where(x => x.UserId == user.Id && x.TokenHash == tokenHash && x.TokenType == TokenType.PasswordRecovery
            && x.UsedAt == null
            && x.RevokedAt == null
            && x.ExpiresAt > now)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.UsedAt, now).SetProperty(x => x.ModifiedAt, now));
        if (updated != 1)
        {
            return false;
        }

        user.PasswordHash = users.PasswordHasher.HashPassword(user, newPassword);
        await db.UserTokens.Where(x => x.UserId == user.Id && x.TokenType == TokenType.PasswordRecovery && x.UsedAt == null
            && x.RevokedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.RevokedAt, now).SetProperty(x => x.ModifiedAt, now));
        var result = await users.UpdateAsync(user);
        if (!result.Succeeded)
        {
            return false;
        }

        await transaction.CommitAsync();
        return true;
    }

    private static string DescribeErrors(IdentityResult result)
    {
        return string.Join(" ", result.Errors.Select(x => x.Description));
    }

}
