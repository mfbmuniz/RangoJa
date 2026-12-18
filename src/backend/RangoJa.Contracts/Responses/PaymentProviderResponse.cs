using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class PaymentProviderResponse
{
    public long Id
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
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
