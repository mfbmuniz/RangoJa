using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class StateResponse
{
    public long Id
    {
        get; set;
    }
    public long CountryId
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public string Acronym { get; set; } = string.Empty;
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
