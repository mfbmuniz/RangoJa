using RangoJa.Domain.Entities;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<PaginatedResponse<UserSummaryResponse>> SearchAsync(
        UserFilterRequest filter,
        CancellationToken cancellationToken);
}
