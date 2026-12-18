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
public sealed class PaymentController : ControllerBase
{
    private readonly IPaymentService service;

    public PaymentController(IPaymentService service)
    {
        this.service = service;
    }

    [HttpGet("~/api/payment-providers")]
    [Authorize]
    [EndpointDescription("Consulta implementada usando os dados persistidos.")]
    [ProducesResponseType(typeof(IReadOnlyList<PaymentProviderResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<PaymentProviderResponse>>> GetProviders(
        CancellationToken cancellationToken)
    {
        var result = await service.GetProvidersAsync(
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/orders/{orderId:long}/available-payment-providers")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(IReadOnlyList<PaymentProviderResponse>), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<IReadOnlyList<PaymentProviderResponse>>> GetAvailableProviders(
        [FromRoute] long orderId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetAvailableProvidersAsync(
            orderId,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }

    [HttpGet("~/api/orders/{orderId:long}/payments")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaymentResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaymentResponse?>> GetPayment(
        [FromRoute] long orderId,
        CancellationToken cancellationToken)
    {
        var result = await service.GetPaymentAsync(
            orderId,
            User.GetRequiredUserId(),
            cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("~/api/orders/{orderId:long}/payments")]
    [Authorize]
    [EndpointDescription("Pendente de implementação de negócio. O service lança NotImplementedException; autorização contextual ainda precisa ser implementada.")]
    [ProducesResponseType(typeof(PaymentResponse), 200)]
    [ProducesResponseType(501)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<ActionResult<PaymentResponse>> Process(
        [FromRoute] long orderId,
        [FromBody] ProcessPaymentRequest request,
        CancellationToken cancellationToken)
    {
        var result = await service.ProcessAsync(
            orderId,
            request,
            User.GetRequiredUserId(),
            cancellationToken);
        return Ok(result);
    }
}

