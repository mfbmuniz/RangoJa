using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateGlobalConfigurationRequest
{
    public decimal ServiceTax
    {
        get; set;
    }
    public decimal MaxDeliveryRadius
    {
        get; set;
    }

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
