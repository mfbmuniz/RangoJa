using RangoJa.Contracts.Requests;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Services;

public sealed class AddressService(IAddressRepository addresses, ICityRepository cities) : IAddressService
{
    public async Task<IReadOnlyList<Address>> ResolveAsync(List<CreateAddressRequest> requests)
    {
        var existing = (await addresses.GetAllAsync()).ToList();
        var result = new List<Address>();
        foreach (var request in requests)
        {
            if (await cities.GetByIdAsync(request.CityId) is null)
            {
                throw new ArgumentException("Cidade não encontrada.");
            }

            var cep = string.Concat(request.PostalCode.Where(char.IsDigit));
            var number = request.Number.Trim().ToUpperInvariant();
            var complement = (request.AdditionalInfo ?? "").Trim().ToUpperInvariant();
            if (cep.Length == 0)
            {
                throw new ArgumentException("CEP obrigatório.");
            }

            var address = existing.FirstOrDefault(x => string.Concat(x.PostalCode.Where(char.IsDigit)) == cep
                && x.Number.Trim().ToUpperInvariant() == number
                && (x.AdditionalInfo ?? "").Trim().ToUpperInvariant() == complement);
            if (address is null)
            {
                address = new Address

                {
                    CityId = request.CityId,
                    Street = request.Street.Trim(),
                    Number = number,
                    AdditionalInfo = complement,
                    Neighborhood = request.Neighborhood.Trim(),
                    PostalCode = cep,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    Description = request.Description
                };
                addresses.Insert(address);
                existing.Add(address);
            }

            if (!result.Contains(address))
            {
                result.Add(address);
            }
        }

        return result;
    }
}
