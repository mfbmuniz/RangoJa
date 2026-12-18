using Microsoft.AspNetCore.Http;
using RangoJa.Contracts.Responses;
using RangoJa.API.Extensions;
using RangoJa.API.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RangoJa.Contracts.Requests;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.API.Controllers;

[ApiController]
[Route("api/restaurants")]
public sealed class RestaurantsController(IRestaurantService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id)
    {
        var x = await service.GetAsync(id);
        return x is null ? NotFound() : Ok(x);
    }

    [HttpPost, Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Create(CreateRestaurantRequest request)
    {
        var id = await service.CreateAsync(request);
        return CreatedAtAction(nameof(Get), new
        {
            id
        }, new
        {
            id
        });
    }

    [HttpPut("{id:long}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Update(long id, UpdateRestaurantRequest request)
    {
        return await service.UpdateAsync(id, request) ? NoContent() : NotFound();
    }

    [HttpDelete("{id:long}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> Delete(long id)
    {
        return await service.DeleteAsync(id) ? NoContent() : NotFound();
    }

    [HttpGet("~/api/restaurants/available")]
    [Authorize]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(PaginatedResponse<RestaurantResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<RestaurantResponse>>> GetAvailable(
        [FromQuery] RestaurantFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAvailableAsync(
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/my-restaurants")]
    [Authorize]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(PaginatedResponse<RestaurantResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<RestaurantResponse>>> GetMine(
        [FromQuery] RestaurantFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetMineAsync(
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/owners")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(IReadOnlyList<RestaurantOwnerResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<RestaurantOwnerResponse>>> GetOwners(
        [FromRoute] long restaurantId,
        [FromQuery] PaginationRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetOwnersAsync(
            restaurantId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/owners/{userId:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(RestaurantOwnerDetailsResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantOwnerDetailsResponse>> GetOwner(
        [FromRoute] long restaurantId,
        [FromRoute] long userId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetOwnerAsync(
            restaurantId,
            userId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost("~/api/restaurants/{restaurantId:long}/owners")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(RestaurantOwnerResponse), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantOwnerResponse>> AssignOwner(
        [FromRoute] long restaurantId,
        [FromBody] AssignRestaurantOwnerRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.AssignOwnerAsync(
            restaurantId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return StatusCode(201, result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/employees")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(IReadOnlyList<RestaurantEmployeeResponse>), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<RestaurantEmployeeResponse>>> GetEmployees(
        [FromRoute] long restaurantId,
        [FromQuery] PaginationRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetEmployeesAsync(
            restaurantId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/employees/{userId:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(RestaurantEmployeeDetailsResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantEmployeeDetailsResponse>> GetEmployee(
        [FromRoute] long restaurantId,
        [FromRoute] long userId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetEmployeeAsync(
            restaurantId,
            userId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost("~/api/restaurants/{restaurantId:long}/employees")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(RestaurantEmployeeResponse), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantEmployeeResponse>> AssignEmployee(
        [FromRoute] long restaurantId,
        [FromBody] AssignRestaurantEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.AssignEmployeeAsync(
            restaurantId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return StatusCode(201, result);
    }

    [HttpPost("~/api/restaurants/{restaurantId:long}/employees/new-user")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(RestaurantEmployeeDetailsResponse), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantEmployeeDetailsResponse>> CreateEmployee(
        [FromRoute] long restaurantId,
        [FromBody] CreateRestaurantEmployeeUserRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateEmployeeAsync(
            restaurantId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return StatusCode(201, result);
    }

    [HttpPut("~/api/restaurants/{restaurantId:long}/employees/{userId:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Consulta ou mantém os dados conforme as permissões do usuário.")]
    [ProducesResponseType(typeof(RestaurantEmployeeDetailsResponse), 200)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantEmployeeDetailsResponse>> UpdateEmployee(
        [FromRoute] long restaurantId,
        [FromRoute] long userId,
        [FromBody] UpdateRestaurantEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateEmployeeAsync(
            restaurantId,
            userId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

