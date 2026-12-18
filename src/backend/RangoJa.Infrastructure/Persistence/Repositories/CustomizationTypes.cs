using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;
using Microsoft.EntityFrameworkCore;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class CustomizationTypesRepository(RangoJaDbContext context) : Repository<CustomizationType>(context), ICustomizationTypesRepository
{
    public async Task<IReadOnlyList<CustomizationType>> GetCustomizationTypesAsync(
        List<long> customizationTypeIds,
        CancellationToken cancellationToken)
    {
        var types = await context.CustomizationTypes
            .Where(type => customizationTypeIds.Contains(type.Id))
            .ToListAsync(cancellationToken);

        var foundIds = types.Select(type => type.Id).ToHashSet();
        var missingIds = customizationTypeIds
            .Where(id => !foundIds.Contains(id))
            .Distinct()
            .ToList();

        if (missingIds.Count > 0)
        {
            throw new KeyNotFoundException(
                $"Customization types não encontrados: {string.Join(", ", missingIds)}");
        }

        return types;
    }
}
