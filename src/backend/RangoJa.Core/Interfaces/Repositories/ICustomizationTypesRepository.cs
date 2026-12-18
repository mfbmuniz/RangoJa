using RangoJa.Contracts.Responses;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Repositories;

public interface ICustomizationTypesRepository : IRepository<CustomizationType>
{
    Task <IReadOnlyList<CustomizationType>> GetCustomizationTypesAsync(List<long> customizationTypeIds, CancellationToken cancellationToken);
}
