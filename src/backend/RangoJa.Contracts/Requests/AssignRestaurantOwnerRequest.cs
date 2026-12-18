using System.ComponentModel.DataAnnotations;
using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Requests;

public sealed class AssignRestaurantOwnerRequest
{
    [Range(1, long.MaxValue)]
    public long UserId
    {
        get; set;
    }

}
