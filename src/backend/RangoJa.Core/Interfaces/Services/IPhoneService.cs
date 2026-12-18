using RangoJa.Contracts.Requests;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Services;

public interface IPhoneService
{
    Task<IReadOnlyList<Phone>> ResolveAsync(List<CreatePhoneRequest> requests);
}
