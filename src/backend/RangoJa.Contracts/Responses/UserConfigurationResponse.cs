using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class UserConfigurationResponse
{
    public long Id
    {
        get; set;
    }
    public long UserId
    {
        get; set;
    }
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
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
