using Microsoft.EntityFrameworkCore;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class RestaurantAccessRepository : IRestaurantAccessRepository
{
    private readonly RangoJaDbContext _context;

    public RestaurantAccessRepository(RangoJaDbContext context)
    {
        _context = context;
    }

    public Task<bool> IsAdministratorAsync(long userId, CancellationToken cancellationToken)
    {
        return _context.UserRoles.AnyAsync(
            link => link.UserId == userId &&
                (link.Role.Name == "ADMIN" || link.Role.Name == "DEV"),
            cancellationToken);
    }

    public Task<bool> HasRoleAsync(long userId, string roleName, CancellationToken cancellationToken)
    {
        return _context.UserRoles.AnyAsync(
            link => link.UserId == userId && link.Role.Name == roleName,
            cancellationToken);
    }

    public async Task<bool> CanBrowseAsync(
        long restaurantId, long userId, CancellationToken cancellationToken)
    {
        if (await IsAdministratorAsync(userId, cancellationToken))
            return true;

        var isStaff = await _context.UserRoles.AnyAsync(link => link.UserId == userId &&
            (link.Role.Name == "RESTAURANTOWNER" ||
             link.Role.Name == "RESTAURANTEMPLOYEE" ||
             link.Role.Name == "TECHSUPPORT"), cancellationToken);

        return !isStaff || await CanManageAsync(restaurantId, userId, cancellationToken);
    }

    public Task<bool> IsOwnerAsync(long restaurantId, long userId, CancellationToken cancellationToken)
    {
        return _context.RestaurantOwners.AnyAsync(
            link => link.RestaurantId == restaurantId && link.UserId == userId,
            cancellationToken);
    }

    public async Task<bool> CanManageAsync(
        long restaurantId,
        long userId,
        CancellationToken cancellationToken)
    {
        if (await IsAdministratorAsync(userId, cancellationToken))
        {
            return true;
        }

        if (await IsOwnerAsync(restaurantId, userId, cancellationToken))
        {
            return true;
        }

        return await _context.RestaurantEmployees.AnyAsync(
            link => link.RestaurantId == restaurantId && link.UserId == userId,
            cancellationToken);
    }
}
