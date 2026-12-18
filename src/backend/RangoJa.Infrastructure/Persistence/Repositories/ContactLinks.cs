using Microsoft.EntityFrameworkCore;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Domain.Entities;
using RangoJa.Infrastructure.Persistence.Database;

namespace RangoJa.Infrastructure.Persistence.Repositories;

public sealed class ContactLinks(RangoJaDbContext db) : IContactLinks
{
    public async Task<(List<AddressResponse> Addresses, List<PhoneResponse> Phones)> ReadAsync(
        long id,
        bool restaurant)
    {
        var addresses = restaurant
            ? db.RestaurantAddresses.Where(x => x.RestaurantId == id).Select(x => x.Address)
            : db.UserAddresses.Where(x => x.UserId == id).Select(x => x.Address);

        var phones = restaurant
            ? db.RestaurantPhones.Where(x => x.RestaurantId == id).Select(x => x.Phone)
            : db.UserPhones.Where(x => x.UserId == id).Select(x => x.Phone);

        var addressResponses = await addresses.Select(x => new AddressResponse
        {
            Id = x.Id,
            CityId = x.CityId,
            Street = x.Street,
            Number = x.Number,
            AdditionalInfo = x.AdditionalInfo,
            Neighborhood = x.Neighborhood,
            PostalCode = x.PostalCode,
            Latitude = x.Latitude,
            Longitude = x.Longitude,
            Description = x.Description,
            CreatedAt = x.CreatedAt
        })
            .ToListAsync();

        var phoneResponses = await phones.Select(x => new PhoneResponse
        {
            Id = x.Id,
            Number = x.Number,
            Type = x.Type,
            Description = x.Description,
            CreatedAt = x.CreatedAt
        })
            .ToListAsync();

        return (addressResponses, phoneResponses);
    }

    public async Task SetUserAsync(long id, IReadOnlyList<Address>? addresses, IReadOnlyList<Phone>? phones)
    {
        if (addresses is not null)
        {
            var old = await db.UserAddresses.Where(x => x.UserId == id).ToListAsync();
            foreach (var link in old.Where(x => !addresses.Any(a => a.Id == x.AddressId)))
            {
                db.UserAddresses.Remove(link);
            }

            foreach (var item in addresses.Where(a => !old.Any(x => x.AddressId == a.Id)))
            {
                db.UserAddresses.Add(new UserAddress
                {
                    UserId = id,
                    AddressId = item.Id
                });
            }
        }

        if (phones is not null)
        {
            var old = await db.UserPhones.Where(x => x.UserId == id).ToListAsync();
            foreach (var link in old.Where(x => !phones.Any(a => a.Id == x.PhoneId)))
            {
                db.UserPhones.Remove(link);
            }

            foreach (var item in phones.Where(a => !old.Any(x => x.PhoneId == a.Id)))
            {
                db.UserPhones.Add(new UserPhone
                {
                    UserId = id,
                    PhoneId = item.Id
                });
            }
        }
    }

    public async Task SetRestaurantAsync(long id, IReadOnlyList<Address>? addresses, IReadOnlyList<Phone>? phones)
    {
        if (addresses is not null)
        {
            var old = await db.RestaurantAddresses.Where(x => x.RestaurantId == id).ToListAsync();
            foreach (var link in old.Where(x => !addresses.Any(a => a.Id == x.AddressId)))
            {
                db.RestaurantAddresses.Remove(link);
            }

            foreach (var item in addresses.Where(a => !old.Any(x => x.AddressId == a.Id)))
            {
                db.RestaurantAddresses.Add(new RestaurantAddress
                {
                    RestaurantId = id,
                    AddressId = item.Id
                });
            }
        }

        if (phones is not null)
        {
            var old = await db.RestaurantPhones.Where(x => x.RestaurantId == id).ToListAsync();
            foreach (var link in old.Where(x => !phones.Any(a => a.Id == x.PhoneId)))
            {
                db.RestaurantPhones.Remove(link);
            }

            foreach (var item in phones.Where(a => !old.Any(x => x.PhoneId == a.Id)))
            {
                db.RestaurantPhones.Add(new RestaurantPhone
                {
                    RestaurantId = id,
                    PhoneId = item.Id
                });
            }
        }
    }
}
