using RangoJa.Domain.Enums;

namespace RangoJa.Contracts.Responses;

public sealed class PermissionRoleResponse
{
    public long Id
    {
        get; set;
    }
    public long RoleId
    {
        get; set;
    }
    public long PermissionId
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
