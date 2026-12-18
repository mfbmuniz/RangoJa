using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class RestaurantPhone : BaseEntity
{
    public long RestaurantId
    {
        get; set;
    }
    public long PhoneId
    {
        get; set;
    }
}
