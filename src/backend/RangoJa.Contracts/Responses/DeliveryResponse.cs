using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class DeliveryResponse
{
    public long Id
    {
        get; set;
    }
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
