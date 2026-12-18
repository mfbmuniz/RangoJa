using Microsoft.EntityFrameworkCore;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class UserRoleRepository(RangoJaDbContext context) : Repository<UserRole>(context), IUserRoleRepository
{

    public async Task<IReadOnlyList<RoleResponse>> GetUserRolesAsync(long callerUserId, CancellationToken cancellationToken)
    {
        try
        {
            var roles = await context.Set<UserRole>()
                .AsNoTracking()
                .Where(ur => ur.UserId == callerUserId)
                .Select(ur => new RoleResponse
                {
                    Id = ur.Role.Id,
                    Name = ur.Role.Name,
                    Description = ur.Role.Description
                })
                .ToListAsync(cancellationToken);

            return roles;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetRolesAsync: {ex.Message}");
            Console.WriteLine(ex.ToString());
            throw;
        }
    }

}
