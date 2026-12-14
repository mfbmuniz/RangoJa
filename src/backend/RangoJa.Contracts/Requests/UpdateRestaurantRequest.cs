using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateRestaurantRequest
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    public RestaurantStatus RestaurantStatus { get; set; }
    public string? Description { get; set; }
}
