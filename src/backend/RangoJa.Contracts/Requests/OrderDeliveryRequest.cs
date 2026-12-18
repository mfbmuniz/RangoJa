using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class OrderDeliveryRequest
{
    [Range(1, long.MaxValue)]
    public long OriginAddressId
    {
        get; set;
    }

    [Range(1, long.MaxValue)]
    public long DestinationAddressId
    {
        get; set;
    }

    [Range(1, long.MaxValue)]
    public long FreightChargeId
    {
        get; set;
    }

}
