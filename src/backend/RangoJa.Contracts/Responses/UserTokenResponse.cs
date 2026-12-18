using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class UserTokenResponse
{
    public long Id
    {
        get; set;
    }
    public long UserId
    {
        get; set;
    }
    public TokenType TokenType
    {
        get; set;
    }
    public DateTime ExpiresAt
    {
        get; set;
    }
    public DateTime? UsedAt
    {
        get; set;
    }
    public DateTime? RevokedAt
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
