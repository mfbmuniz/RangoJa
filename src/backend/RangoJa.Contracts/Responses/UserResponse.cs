using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class UserResponse
{
    public List<AddressResponse> Addresses { get; set; } = [];
    public List<PhoneResponse> Phones { get; set; } = [];
    public long Id
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserStatus UserStatus
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
    public DateTime CreatedAt
    {
        get; set;
    }
    public DateTime? ModifiedAt
    {
        get; set;
    }
    public DateTime? DeletedAt
    {
        get; set;
    }
}
