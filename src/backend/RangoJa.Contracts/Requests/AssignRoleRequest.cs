using System.ComponentModel.DataAnnotations;

namespace RangoJa.Contracts.Requests;

public sealed class AssignRoleRequest
{
    [Required]
    public string Role { get; set; } = string.Empty;
}
