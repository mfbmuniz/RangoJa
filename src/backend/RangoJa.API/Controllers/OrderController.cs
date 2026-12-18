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
public sealed class OrderController : ControllerBase
{
    private readonly IOrderService service;

    public OrderController(IOrderService service)
    {
        this.service = service;
    }

    [HttpPost("~/api/orders")]
    [Authorize(Roles = RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE + "," + RoleNames.CLIENT)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(OrderDetailsResponse), 201)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<OrderDetailsResponse>> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.CreateAsync(
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return StatusCode(201, result);
    }

    [HttpGet("~/api/orders/{orderId:long}")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(OrderDetailsResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<OrderDetailsResponse>> GetById(
        [FromRoute] long orderId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(
            orderId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/orders/my-orders")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaginatedResponse<OrderResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<OrderResponse>>> GetMine(
        [FromQuery] OrderFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetMineAsync(
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/orders/my-orders/history")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaginatedResponse<OrderResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<OrderResponse>>> GetMyHistory(
        [FromQuery] OrderFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetMyHistoryAsync(
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/orders")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaginatedResponse<OrderResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<OrderResponse>>> GetRestaurantOrders(
        [FromRoute] long restaurantId,
        [FromQuery] OrderFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetRestaurantOrdersAsync(
            restaurantId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/restaurants/{restaurantId:long}/orders/history")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaginatedResponse<OrderResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaginatedResponse<OrderResponse>>> GetRestaurantHistory(
        [FromRoute] long restaurantId,
        [FromQuery] OrderFilterRequest filter,
        CancellationToken cancellationToken)
    {
        var result = await service.GetRestaurantHistoryAsync(
            restaurantId,
            filter,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/orders/{orderId:long}/available-actions")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(OrderAvailableActionsResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<OrderAvailableActionsResponse>> GetAvailableActions(
        [FromRoute] long orderId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAvailableActionsAsync(
            orderId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPost("~/api/orders/estimate")]
    [Authorize(Roles = RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE + "," + RoleNames.CLIENT)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(OrderEstimateResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<OrderEstimateResponse>> Estimate(
        [FromBody] OrderEstimateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.EstimateAsync(
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

