using RangoJa.Domain.Entities;
using RangoJa.Contracts.Responses;

namespace RangoJa.Core.Interfaces.Repositories;

public interface IContactLinks
{
    Task<(List<AddressResponse> Addresses, List<PhoneResponse> Phones)> ReadAsync(
        long id,
        bool restaurant);

    Task SetUserAsync(long id, IReadOnlyList<Address>? addresses, IReadOnlyList<Phone>? phones);
    Task SetRestaurantAsync(long id, IReadOnlyList<Address>? addresses, IReadOnlyList<Phone>? phones);
}
