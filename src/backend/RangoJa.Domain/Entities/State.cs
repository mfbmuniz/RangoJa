using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class State : BaseEntity
{
    public long CountryId
    {
        get; set;
    }
    public string Name { get; set; } = string.Empty;
    public string Acronym { get; set; } = string.Empty;
}
