using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class RestaurantEmployee : BaseEntity
{
    public long RestaurantId
    {
        get; set;
    }
    public long UserId
    {
        get; set;
    }
}
