using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class RestaurantEmployeeResponse
{
    public long Id
    {
        get; set;
    }
    public long RestaurantId
    {
        get; set;
    }
    public long UserId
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
