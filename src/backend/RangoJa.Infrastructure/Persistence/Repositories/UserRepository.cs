using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using Microsoft.EntityFrameworkCore;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(RangoJaDbContext context) : Repository<User>(context), IUserRepository
{
    public async Task<PaginatedResponse<UserSummaryResponse>> SearchAsync(
        UserFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var query = context.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(user => user.Name.Contains(name));
        }

        var totalCount = await query.LongCountAsync(cancellationToken);
        var items = await query
            .OrderBy(user => user.Name)
            .ThenBy(user => user.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(user => new UserSummaryResponse
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            })
            .ToListAsync(cancellationToken);

        return new PaginatedResponse<UserSummaryResponse>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }
}
