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
public sealed class GlobalConfigurationController : ControllerBase
{
    private readonly IGlobalConfigurationService service;

    public GlobalConfigurationController(IGlobalConfigurationService service)
    {
        this.service = service;
    }

    [HttpGet("~/api/global-configurations")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV)]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(GlobalConfigurationResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<GlobalConfigurationResponse>> Get(
        CancellationToken cancellationToken)
    {
        var result = await service.GetAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpPut("~/api/global-configurations")]
    [Authorize(Roles = RoleNames.ADMIN + "," + RoleNames.DEV)]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(GlobalConfigurationResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<GlobalConfigurationResponse>> Update(
        [FromBody] UpdateGlobalConfigurationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.UpdateAsync(
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

