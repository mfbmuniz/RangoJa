using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class CreateRestaurantEmployeeRequest
{
    [Range(1, long.MaxValue)]
    public long RestaurantId
    {
        get; set;
    }

    [Range(1, long.MaxValue)]
    public long UserId
    {
        get; set;
    }

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
