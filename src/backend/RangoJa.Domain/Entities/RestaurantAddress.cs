using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class RestaurantAddress : BaseEntity
{
    public long RestaurantId
    {
        get; set;
    }
    public long AddressId
    {
        get; set;
    }
}
