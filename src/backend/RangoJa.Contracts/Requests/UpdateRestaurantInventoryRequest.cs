using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateRestaurantInventoryRequest
{
    [Range(1, long.MaxValue)]
    public long RestaurantId { get; set; }
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    public decimal CurrentQuantity { get; set; }
    public decimal MinimumQuantity { get; set; }
    public MeasurementUnit MeasurementUnit { get; set; }
    [StringLength(4000)]
    public string? Description { get; set; }
}
