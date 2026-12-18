using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class FreightCharge : BaseEntity
{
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
}
