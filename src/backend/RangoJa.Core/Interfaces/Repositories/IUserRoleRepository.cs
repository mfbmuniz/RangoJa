using RangoJa.Contracts.Responses;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IUserRoleRepository : IRepository<UserRole>
{
    public Task<IReadOnlyList<RoleResponse>> GetUserRolesAsync(long callerUserId, CancellationToken cancellationToken);
}
