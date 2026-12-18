using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class PhoneResponse
{
    public long Id
    {
        get; set;
    }
    public string Number { get; set; } = string.Empty;
    public PhoneType Type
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
