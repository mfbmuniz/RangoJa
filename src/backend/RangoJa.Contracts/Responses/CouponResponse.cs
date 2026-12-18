using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class CouponResponse
{
    public long Id
    {
        get; set;
    }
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
