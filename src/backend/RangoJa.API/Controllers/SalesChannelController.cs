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
public sealed class SalesChannelController : ControllerBase
{
    private readonly ISalesChannelService service;

    public SalesChannelController(ISalesChannelService service)
    {
        this.service = service;
    }

    [HttpGet("~/api/sales-channels")]
    [Authorize]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<SalesChannelResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<SalesChannelResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        var result = await service.GetAllAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/sales-channels/available")]
    [Authorize]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<SalesChannelResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<SalesChannelResponse>>> GetAvailable(
        CancellationToken cancellationToken)
    {
        var result = await service.GetAvailableAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/sales-channels/{id:long}")]
    [Authorize]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(SalesChannelResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<SalesChannelResponse>> GetById(
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        var result = await service.GetByIdAsync(
            id,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

