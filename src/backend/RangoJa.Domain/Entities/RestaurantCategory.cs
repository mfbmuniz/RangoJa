using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class RestaurantCategory : BaseEntity
{
    public long RestaurantId
    {
        get; set;
    }
    public long CategoryId
    {
        get; set;
    }
}
