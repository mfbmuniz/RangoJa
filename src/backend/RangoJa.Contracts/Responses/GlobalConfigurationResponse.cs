using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class GlobalConfigurationResponse
{
    public long Id
    {
        get; set;
    }
    public decimal ServiceTax
    {
        get; set;
    }
    public decimal MaxDeliveryRadius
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
