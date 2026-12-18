using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class Restaurant : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public RestaurantStatus RestaurantStatus
    {
        get; set;
    }
}
