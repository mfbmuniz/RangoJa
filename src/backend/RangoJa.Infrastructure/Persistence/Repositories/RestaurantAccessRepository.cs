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
            link => link.UserId == userId && link.Role.Name == "ADMIN",
            cancellationToken);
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
