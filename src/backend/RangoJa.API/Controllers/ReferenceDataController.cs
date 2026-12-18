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
public sealed class ReferenceDataController : ControllerBase
{
    private readonly IReferenceDataService service;

    public ReferenceDataController(IReferenceDataService service)
    {
        this.service = service;
    }

    [HttpGet("~/api/reference-data/categories")]
    [Authorize]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<CategoryResponse>>> GetCategories(
        CancellationToken cancellationToken)
    {
        var result = await service.GetCategoriesAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/reference-data/measurement-units")]
    [Authorize]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<EnumOptionResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<EnumOptionResponse>>> GetMeasurementUnits(
        CancellationToken cancellationToken)
    {
        var result = await service.GetMeasurementUnitsAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/reference-data/menu-item-types")]
    [Authorize]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<EnumOptionResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<EnumOptionResponse>>> GetMenuItemTypes(
        CancellationToken cancellationToken)
    {
        var result = await service.GetMenuItemTypesAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/reference-data/order-statuses")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<OrderStatusResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<OrderStatusResponse>>> GetOrderStatuses(
        CancellationToken cancellationToken)
    {
        var result = await service.GetOrderStatusesAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/reference-data/payment-statuses")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV + "," + RoleNames.TECHSUPPORT + "," + RoleNames.RESTAURANTOWNER + "," + RoleNames.RESTAURANTEMPLOYEE)]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<EnumOptionResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<EnumOptionResponse>>> GetPaymentStatuses(
        CancellationToken cancellationToken)
    {
        var result = await service.GetPaymentStatusesAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

