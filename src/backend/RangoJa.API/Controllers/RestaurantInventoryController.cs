using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RangoJa.API.Authorization;
using RangoJa.API.Extensions;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.API.Controllers;

[ApiController]
[Route("api")]
public sealed class RestaurantInventoryController : ControllerBase
{
    private readonly IRestaurantInventoryService service;

    public RestaurantInventoryController(IRestaurantInventoryService service)
    {
        this.service = service;
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/inventory")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Operação administrativa de estoque com autorização contextual e dados persistidos.")]
    [ProducesResponseType(typeof(PaginatedResponse<RestaurantInventoryResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<RestaurantInventoryResponse>>> GetInventoryItems(
        [FromRoute] long restaurantId,
        [FromQuery] RestaurantInventoryFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetInventoryItemsAsync(
            restaurantId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/inventory/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Operação administrativa de estoque com autorização contextual e dados persistidos.")]
    [ProducesResponseType(typeof(RestaurantInventoryResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantInventoryResponse>> GetRestaurantInventory(
        [FromRoute] long restaurantId,
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetRestaurantInventoryAsync(
            restaurantId,
            id,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost("~/api/restaurants/{restaurantId:long}/inventory")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Operação administrativa de estoque com autorização contextual e dados persistidos.")]
    [ProducesResponseType(typeof(RestaurantInventoryResponse), 201)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantInventoryResponse>> CreateRestaurantInventory(
        [FromRoute] long restaurantId,
        [FromBody] CreateRestaurantInventoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateRestaurantInventoryAsync(
            restaurantId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return StatusCode(201, result);
    }

    [HttpPut("~/api/restaurants/{restaurantId:long}/inventory/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Operação administrativa de estoque com autorização contextual e dados persistidos.")]
    [ProducesResponseType(typeof(RestaurantInventoryResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<RestaurantInventoryResponse>> UpdateRestaurantInventory(
        [FromRoute] long restaurantId,
        [FromRoute] long id,
        [FromBody] UpdateRestaurantInventoryRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateRestaurantInventoryAsync(
            restaurantId,
            id,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpDelete("~/api/restaurants/{restaurantId:long}/inventory/{id:long}")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER)]
    [EndpointDescription("Operação administrativa de estoque com autorização contextual e dados persistidos.")]
    [ProducesResponseType(204)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> DeleteRestaurantInventory(
        [FromRoute] long restaurantId,
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        await service.DeleteRestaurantInventoryAsync(
            restaurantId,
            id,
            User.GetRequiredUserId(),
            cancellationToken);
        return NoContent();
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/inventory/available-menu-items")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Operação administrativa de estoque com autorização contextual e dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<RestaurantInventoryResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<RestaurantInventoryResponse>>> GetAvailableMenuItems(
        [FromRoute] long restaurantId,
        [FromQuery] RestaurantInventoryFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAvailableMenuItemsAsync(
            restaurantId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

