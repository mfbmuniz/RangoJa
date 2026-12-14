using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateRestaurantMenuRequest
{
    [Range(1, long.MaxValue)]
    public long RestaurantId { get; set; }
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    public DateTime? StartMenuDate { get; set; }
    public DateTime? EndMenuDate { get; set; }
    public MenuStatus MenuStatus { get; set; }
    public string? Description { get; set; }
}
