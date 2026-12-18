using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class AntiFraudAnalysis : BaseEntity
{
    public AntiFraudResult Result
    {
        get; set;
    }
    public decimal Score
    {
        get; set;
    }
    public string? Observations
    {
        get; set;
    }
}
