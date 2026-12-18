using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using Microsoft.EntityFrameworkCore;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class RestaurantInventoryRepository(RangoJaDbContext context) : Repository<RestaurantInventory>(context), IRestaurantInventoryRepository
{
    public async Task<PaginatedResponse<RestaurantInventoryResponse>> SearchAsync(
        long restaurantId,
        RestaurantInventoryFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var query = context.RestaurantInventory.AsNoTracking()
            .Where(item => item.RestaurantId == restaurantId);

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            var name = filter.Name.Trim();
            query = query.Where(item => item.Name.Contains(name));
        }

        if (filter.MeasurementUnit.HasValue)
        {
            query = query.Where(item => item.MeasurementUnit == filter.MeasurementUnit.Value);
        }

        var total = await query.LongCountAsync(cancellationToken);
        var items = await query.OrderBy(item => item.Name).ThenBy(item => item.Id)
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .Select(item => new RestaurantInventoryResponse
            {
                Id = item.Id,
                RestaurantId = item.RestaurantId,
                Name = item.Name,
                CurrentQuantity = item.CurrentQuantity,
                MinimumQuantity = item.MinimumQuantity,
                ReservedQuantity = item.ReservedQuantity,
                MeasurementUnit = item.MeasurementUnit,
                Description = item.Description,
                CreatedAt = item.CreatedAt,
                ModifiedAt = item.ModifiedAt,
                DeletedAt = item.DeletedAt
            }).ToListAsync(cancellationToken);

        return new PaginatedResponse<RestaurantInventoryResponse>
        {
            Items = items,
            TotalCount = total,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public Task<bool> HasMenuLinksAsync(long inventoryId, CancellationToken cancellationToken)
    {
        return context.RestaurantMenuItems.AnyAsync(
            item => item.InventoryId == inventoryId,
            cancellationToken);
    }
}
