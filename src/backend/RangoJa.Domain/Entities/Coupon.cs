using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public class Coupon : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DiscountType DiscountType
    {
        get; set;
    }
    public decimal DiscountValue
    {
        get; set;
    }
    public decimal? MinimumOrderValue
    {
        get; set;
    }
    public decimal? MaximumDiscountValue
    {
        get; set;
    }
    public DateTime? StartDate
    {
        get; set;
    }
    public DateTime? EndDate
    {
        get; set;
    }
    public bool IsActive
    {
        get; set;
    }
}
