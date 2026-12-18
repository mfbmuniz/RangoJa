using RangoJa.Contracts.Responses;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IPermissionRoleRepository : IRepository<PermissionRole>
{
    Task<IReadOnlyList<PermissionResponse>> GetPermissionsByRoleListAsync(IReadOnlyList<RoleResponse> roles, CancellationToken cancellationToken);
    Task<IReadOnlyList<PermissionResponse>> GetPermissionsByRoleAsync(RoleResponse roles, CancellationToken cancellationToken);
}
