using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateFreightChargeRequest
{
    [Required, StringLength(200)]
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
}
