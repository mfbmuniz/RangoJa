using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class CreateRestaurantCategoryRequest
{
    [Range(1, long.MaxValue)]
    public long RestaurantId
    {
        get; set;
    }

    [Range(1, long.MaxValue)]
    public long CategoryId
    {
        get; set;
    }

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
