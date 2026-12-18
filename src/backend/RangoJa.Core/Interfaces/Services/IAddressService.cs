using RangoJa.Contracts.Requests;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Services;

public interface IAddressService
{
    Task<IReadOnlyList<Address>> ResolveAsync(List<CreateAddressRequest> requests);
}
