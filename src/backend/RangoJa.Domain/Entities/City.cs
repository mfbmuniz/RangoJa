using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class City : BaseEntity
{
    public long StateId
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public string? Acronym
    {
        get; set;
    }
    public string IBGE { get; set; } = string.Empty;
}
