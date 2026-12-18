using RangoJa.Contracts.Requests;
using RangoJa.Core.Interfaces.Repositories;
using RangoJa.Core.Interfaces.Services;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Services;

public sealed class PhoneService(IPhoneRepository phones) : IPhoneService
{
    public async Task<IReadOnlyList<Phone>> ResolveAsync(List<CreatePhoneRequest> requests)
    {
        var existing = (await phones.GetAllAsync()).ToList();
        var result = new List<Phone>();
        foreach (var request in requests)
        {
            var number = string.Concat(request.Number.Where(char.IsDigit));
            if (number.Length == 0 || !Enum.IsDefined(request.Type))
            {
                throw new ArgumentException("Telefone ou tipo inválido.");
            }

            var phone = existing.FirstOrDefault(x => string.Concat(x.Number.Where(char.IsDigit)) == number);
            if (phone is null)
            {
                phone = new Phone

                {
                    Number = number,
                    Type = request.Type,
                    Description = request.Description
                };
                phones.Insert(phone);
                existing.Add(phone);
            }

            if (!result.Contains(phone))
            {
                result.Add(phone);
            }
        }

        return result;
    }
}
