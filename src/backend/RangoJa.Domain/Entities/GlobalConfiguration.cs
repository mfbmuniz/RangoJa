using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public class GlobalConfiguration : BaseEntity
{
    public decimal ServiceTax
    {
        get; set;
    }
    public decimal MaxDeliveryRadius
    {
        get; set;
    }
}
