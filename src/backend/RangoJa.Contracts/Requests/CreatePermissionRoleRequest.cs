using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class CreatePermissionRoleRequest
{
    [Range(1, long.MaxValue)]
    public long RoleId
    {
        get; set;
    }

    [Range(1, long.MaxValue)]
    public long PermissionId
    {
        get; set;
    }

    [StringLength(4000)]
    public string? Description
    {
        get; set;
    }
}
