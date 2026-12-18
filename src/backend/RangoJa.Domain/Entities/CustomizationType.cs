using RangoJa.Domain.Entities.Base;

namespace RangoJa.Domain.Entities;

public sealed class CustomizationType : BaseEntity
{
    public string Code { get; set; } = string.Empty;
    public ICollection<CustomizationTypeItem> Items { get; set; } = new List<CustomizationTypeItem>();
}
