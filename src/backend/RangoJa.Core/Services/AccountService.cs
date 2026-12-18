using System.Security.Cryptography;
using System.Text;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;
using RangoJa.Domain.Enums;

namespace RangoJa.Core.Services;

public sealed class AccountService(
    IAccountStore store,
    IAccessTokenGenerator tokens,
    IRecoveryEmailSender emailSender,
    IAddressService addresses,
    IPhoneService phones,
    IContactLinks links,
    IUnitOfWork work) : IAccountService
{
    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await store.FindByEmailAsync(request.Email.Trim());
        if (user is null || user.UserStatus != UserStatus.Active
            || !await store.CheckPasswordAsync(user, request.Password))
        {
            return null;
        }

        var roles = await store.GetRolesAsync(user.Id);
        return tokens.Generate(user, roles);
    }

    public async Task<(UserResponse? User, string? Error)> RegisterAsync(CreateUserRequest request, bool isAdmin = false)
    {
        if (!isAdmin && request.Roles is { Count: > 0 })
        {
            throw new ArgumentException("Roles adicionais exigem administrador.");
        }

        return await work.ExecuteAsync<(UserResponse? User, string? Error)>(async () =>
        {
            var addressList = request.Addresses is null ? null : await addresses.ResolveAsync(request.Addresses);
            var phoneList = request.Phones is null ? null : await phones.ResolveAsync(request.Phones);
            var user = new User

            {
                Name = request.Name.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                Description = request.Description,
                UserStatus = UserStatus.Active
            };
            var error = await store.CreateWithClientRoleAsync(user, request.Password);
            if (error is not null)
            {
                throw new ArgumentException(error);
            }

            await links.SetUserAsync(user.Id, addressList, phoneList);
            foreach (var role in request.Roles ?? [])
            {
                var roleError = await store.AssignRoleAsync(user.Id, role);
                if (roleError is not null)
                {
                    throw new ArgumentException(roleError);
                }
            }

            return (ToResponse(user), null);
        });
    }

    public async Task<string?> CreateRecoveryTokenAsync(string email)
    {
        var user = await store.FindByEmailAsync(email.Trim());
        if (user is null || user.UserStatus != UserStatus.Active)
        {
            return null;
        }

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        await store.SaveRecoveryTokenAsync(new UserToken
        {
            UserId = user.Id,
            TokenHash = Hash(token),
            TokenType = TokenType.PasswordRecovery,
            ExpiresAt = DateTime.UtcNow.AddMinutes(30)
        });
        return token;
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var user = await store.FindByEmailAsync(request.Email.Trim());
        if (user is null || user.UserStatus != UserStatus.Active)
        {
            return false;
        }

        return await store.ResetPasswordAsync(user, Hash(request.Token), request.NewPassword, DateTime.UtcNow);
    }

    public async Task<IReadOnlyList<UserResponse>> GetUsersAsync()
    {
        var result = new List<UserResponse>();
        foreach (var user in await store.GetUsersAsync())
        {
            result.Add((await GetUserAsync(user.Id))!);
        }

        return result;
    }

    public async Task<UserResponse?> GetUserAsync(long id)
    {
        var user = await store.FindByIdAsync(id);
        if (user is null)
        {
            return null;
        }

        var response = ToResponse(user);
        (response.Addresses, response.Phones) = await links.ReadAsync(id, false);
        return response;
    }

    public async Task<(UserResponse? User, string? Error)> UpdateUserAsync(long id, UpdateUserRequest request, bool isAdmin)
    {
        var user = await store.FindByIdAsync(id);
        if (user is null)
        {
            return (null, null);
        }

        if (!isAdmin && request.UserStatus != user.UserStatus)
        {
            return (null, "Somente administradores podem alterar o status.");
        }

        if (!Enum.IsDefined(request.UserStatus))
        {
            return (null, "Status inválido.");
        }

        return await work.ExecuteAsync<(UserResponse? User, string? Error)>(async () =>
        {
            var addressList = request.Addresses is null ? null : await addresses.ResolveAsync(request.Addresses);
            var phoneList = request.Phones is null ? null : await phones.ResolveAsync(request.Phones);
            user.Name = request.Name.Trim();
            user.Email = request.Email.Trim().ToLowerInvariant();
            user.Description = request.Description;
            user.UserStatus = request.UserStatus;
            var error = await store.UpdateAsync(user);
            if (error is not null)
            {
                throw new ArgumentException(error);
            }

            await work.SaveAsync();
            await links.SetUserAsync(id, addressList, phoneList);
            return (ToResponse(user), null);
        });
    }

    public async Task<bool> DeleteUserAsync(long id)
    {
        var user = await store.FindByIdAsync(id);
        return user is not null && await store.DeleteAsync(user);
    }

    public Task<string?> AssignRoleAsync(long userId, string role)
    {
        return store.AssignRoleAsync(userId, role);
    }

    public Task SendRecoveryEmailAsync(string email, string token)
    {
        return emailSender.SendAsync(email, token);
    }

    private static string Hash(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }

    private static UserResponse ToResponse(User x)
    {
        return new()
        {
            Id = x.Id,
            Name = x.Name,
            Email = x.Email,
            UserStatus = x.UserStatus,
            Description = x.Description,
            CreatedAt = x.CreatedAt,
            ModifiedAt = x.ModifiedAt,
            DeletedAt = x.DeletedAt
        };
    }
}
