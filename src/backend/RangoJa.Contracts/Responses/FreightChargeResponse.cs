using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class FreightChargeResponse
{
    public long Id
    {
        get; set;
    }
    public string TaxName { get; set; } = string.Empty;
    public decimal BaseValue
    {
        get; set;
    }
    public decimal DeliveryRadius
    {
        get; set;
    }
    public DeliveryType DeliveryType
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
