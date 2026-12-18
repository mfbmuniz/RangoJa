using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateCouponRequest
{
    [Required, StringLength(200)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(200)]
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

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
