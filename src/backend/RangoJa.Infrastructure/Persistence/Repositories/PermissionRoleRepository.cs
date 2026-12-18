using Microsoft.EntityFrameworkCore;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class PermissionRoleRepository(RangoJaDbContext context) : Repository<PermissionRole>(context), IPermissionRoleRepository
{

    public Task<IReadOnlyList<PermissionResponse>> GetPermissionsByRoleAsync(RoleResponse role, CancellationToken cancellationToken)
    {
        //retorna todas as ppermissões associadas a este role, atraves da tabela PermissionRole
        throw new NotImplementedException();
    }

    public async Task<IReadOnlyList<PermissionResponse>> GetPermissionsByRoleListAsync(IReadOnlyList<RoleResponse> roles, CancellationToken cancellationToken)
    {
        try
        {
            //var roleIds = roles.Select(r => r.Id).ToList();

            //var permissions = context.Where(pr => roleIds.Contains(pr.RoleId))
            //     .Select(pr => new PermissionResponse
            //     {
            //         Id = pr.Permission.Id,
            //         Name = pr.Permission.Name,
            //         Description = pr.Permission.Description
            //     })
            //     .ToList();

            var roleIds = roles.Select(r => r.Id).ToList();

            var permissions = await context.Set<PermissionRole>()
                .AsNoTracking()
                .Where(pr => roleIds.Contains(pr.RoleId))
                .Select(pr => new PermissionResponse
                {
                    Id = pr.Permission.Id,
                    Name = pr.Permission.Name,
                    Description = pr.Permission.Description
                })
                .Distinct()
                .ToListAsync(cancellationToken);

            return permissions;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in GetCurrentAsync: {ex.Message}");
            Console.WriteLine(ex.ToString());
            throw;
        }

    }
}
