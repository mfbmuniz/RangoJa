using RangoJa.Domain.Entities.Base;
using RangoJa.Domain.Enums;

namespace RangoJa.Domain.Entities;

public partial class UserToken : BaseEntity
{
    public long UserId
    {
        get; set;
    }
    public string TokenHash { get; set; } = string.Empty;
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
}
