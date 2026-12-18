using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class RestaurantInventory : BaseEntity
{
    public long RestaurantId
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public decimal CurrentQuantity
    {
        get; set;
    }
    public decimal MinimumQuantity
    {
        get; set;
    }
    public decimal ReservedQuantity
    {
        get; set;
    }
    public MeasurementUnit MeasurementUnit
    {
        get; set;
    }
}
