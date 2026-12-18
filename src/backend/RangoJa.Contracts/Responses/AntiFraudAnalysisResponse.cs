using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class AntiFraudAnalysisResponse
{
    public long Id
    {
        get; set;
    }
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
