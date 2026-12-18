using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class RestaurantMenu : BaseEntity
{
    public long RestaurantId
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public DateTime? StartMenuDate
    {
        get; set;
    }
    public DateTime? EndMenuDate
    {
        get; set;
    }
    public MenuStatus MenuStatus
    {
        get; set;
    }
}
