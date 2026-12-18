using RangoJa.Contracts.Responses;
using RangoJa.Domain.Entities;

namespace RangoJa.Core.Interfaces.Services;

public interface IAccessTokenGenerator
{
    LoginResponse Generate(User user, IReadOnlyList<string> roles);
}
