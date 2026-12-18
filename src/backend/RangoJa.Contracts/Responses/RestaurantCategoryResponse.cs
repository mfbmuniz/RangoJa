using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RestaurantCategoryResponse
{
    public long Id
    {
        get; set;
    }
    public long RestaurantId
    {
        get; set;
    }
    public long CategoryId
    {
        get; set;
    }
    public string? Description
    {
        get; set;
    }
    public DateTime CreatedAt
    {
        get; set;
    }
    public DateTime? ModifiedAt
    {
        get; set;
    }
    public DateTime? DeletedAt
    {
        get; set;
    }
}
