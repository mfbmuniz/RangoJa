using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RestaurantMenuResponse
{
    public long Id
    {
        get; set;
    }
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
