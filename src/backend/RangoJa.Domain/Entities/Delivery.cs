using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class Delivery : BaseEntity
{
    public long OrderId
    {
        get; set;
    }
    public long? DeliveryBoyId
    {
        get; set;
    }
    public long FreightChargeId
    {
        get; set;
    }
    public long OriginAddressId
    {
        get; set;
    }
    public long DestinationAddressId
    {
        get; set;
    }
    public decimal FreightValue
    {
        get; set;
    }
    public decimal? DistanceKm
    {
        get; set;
    }
    public int? EstimatedDeliveryMinutes
    {
        get; set;
    }
    public DateTime? DeliveryDate
    {
        get; set;
    }
    public DeliveryStatus DeliveryStatus
    {
        get; set;
    }
    public bool IsAuthorized
    {
        get; set;
    }
    public string? Observations
    {
        get; set;
    }
}
