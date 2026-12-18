using Microsoft.AspNetCore.Http;
using RangoJa.Contracts.Responses;
using RangoJa.API.Extensions;
using RangoJa.API.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RangoJa.Contracts.Requests;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.API.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController(IAccountService accounts, IUserService userService) : ControllerBase
{
    private bool CanAccess(long id)
    {
        return User.IsInRole("ADMIN") || User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString();
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        var (user, error) = await accounts.RegisterAsync(request, true);
        return error is null ? StatusCode(201, user) : BadRequest(new
        {
            message = error
        });
    }

    [HttpGet]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await accounts.GetUsersAsync());
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id)
    {
        if (!CanAccess(id))
        {
            return Forbid();
        }

        var user = await accounts.GetUserAsync(id);
        return user is null ? NotFound() : Ok(user);
    }

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, UpdateUserRequest request)
    {
        if (!CanAccess(id))
        {
            return Forbid();
        }

        var (user, error) = await accounts.UpdateUserAsync(id, request, User.IsInRole("ADMIN"));
        return error is not null ? BadRequest(new
        {
            message = error
        }) : user is null ? NotFound() : Ok(user);
    }

    [HttpDelete("{id:long}")]
    public async Task<IActionResult> Delete(long id)
    {
        if (!CanAccess(id))
        {
            return Forbid();
        }

        return await accounts.DeleteUserAsync(id) ? NoContent() : NotFound();
    }

    [HttpPost("{id:long}/roles")]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> AssignRole(long id, AssignRoleRequest request)
    {
        var error = await accounts.AssignRoleAsync(id, request.Role);
        return error is null ? NoContent() : NotFound(new
        {
            message = error
        });
    }

    [HttpGet("~/api/users/me")]
    [Authorize]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(AuthenticatedUserResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<AuthenticatedUserResponse>> GetCurrent(
        CancellationToken cancellationToken)
    {
        var result = await userService.GetCurrentAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPut("~/api/users/me")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(UserResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<UserResponse>> UpdateProfile(
        [FromBody] UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var result = await userService.UpdateProfileAsync(
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/users/search")]
    [Authorize(Roles = RoleNames.ADMIN)]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(PaginatedResponse<UserSummaryResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<UserSummaryResponse>>> Search(
        [FromQuery] UserFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await userService.SearchAsync(
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/users/roles")]
    [Authorize(Roles = RoleNames.ADMIN)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(IReadOnlyList<RoleResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<RoleResponse>>> GetRoles(
        CancellationToken cancellationToken)
    {
        var result = await userService.GetRolesAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/users/permissions")]
    [Authorize(Roles = RoleNames.ADMIN)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(IReadOnlyList<PermissionResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<PermissionResponse>>> GetPermissions(
        CancellationToken cancellationToken)
    {
        var result = await userService.GetPermissionsAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

