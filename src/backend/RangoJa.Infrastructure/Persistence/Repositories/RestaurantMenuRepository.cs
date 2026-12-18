using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class RestaurantMenuRepository(RangoJaDbContext context) : Repository<RestaurantMenu>(context), IRestaurantMenuRepository
{
    public Task<RestaurantMenu?> GetActiveAsync(
        long restaurantId,
        CancellationToken cancellationToken)
    {
        return context.RestaurantMenus.AsNoTracking().FirstOrDefaultAsync(
            menu => menu.RestaurantId == restaurantId &&
                    menu.MenuStatus == MenuStatus.Activated,
            cancellationToken);
    }

    public async Task<PaginatedResponse<RestaurantMenuResponse>> SearchAsync(
        long restaurantId,
        RestaurantMenuFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var query = context.RestaurantMenus.AsNoTracking()
            .Where(menu => menu.RestaurantId == restaurantId);

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(menu => menu.Name.Contains(name));
        }

        if (filter.MenuStatus.HasValue)
        {
            query = query.Where(menu => menu.MenuStatus == filter.MenuStatus.Value);
        }

        var count = await query.LongCountAsync(cancellationToken);
        var items = await query.OrderBy(menu => menu.Name).ThenBy(menu => menu.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(menu => new RestaurantMenuResponse
            {
                Id = menu.Id,
                RestaurantId = menu.RestaurantId,
                Name = menu.Name,
                StartMenuDate = menu.StartMenuDate,
                EndMenuDate = menu.EndMenuDate,
                MenuStatus = menu.MenuStatus,
                Description = menu.Description,
                CreatedAt = menu.CreatedAt,
                ModifiedAt = menu.ModifiedAt,
                DeletedAt = menu.DeletedAt
            }).ToListAsync(cancellationToken);

        return new PaginatedResponse<RestaurantMenuResponse>
        {
            Items = items,
            TotalCount = count,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }
}
