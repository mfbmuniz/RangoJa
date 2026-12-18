using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class UpdateRestaurantMenuRequest
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    public DateTime? StartMenuDate
    {
        get; set;
    }
    public DateTime? EndMenuDate
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
}
