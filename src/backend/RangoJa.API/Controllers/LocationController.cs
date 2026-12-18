using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RangoJa.Contracts.Requests;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.API.Controllers;

[ApiController, Route("api/location")]
public sealed class LocationController(ILocationService service) : ControllerBase
{
    [HttpGet("countries")]
    public async Task<IActionResult> GetCountry()
    {
        return Ok(await service.GetCountryAsync());
    }

    [HttpPost("countries"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> CreateCountry(CreateCountryRequest request)
    {
        return StatusCode(201, new
        {
            id = await service.CreateCountryAsync(request)
        });
    }

    [HttpPut("countries/{id:long}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> UpdateCountry(long id, UpdateCountryRequest request)
    {
        return await service.UpdateCountryAsync(id, request) ? NoContent() : NotFound();
    }

    [HttpDelete("countries/{id:long}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeleteCountry(long id)
    {
        return await service.DeleteCountryAsync(id) ? NoContent() : NotFound();
    }

    [HttpGet("states")]
    public async Task<IActionResult> GetState([FromQuery] long? countryId)
    {
        return Ok(await service.GetStateAsync(countryId));
    }

    [HttpPost("states"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> CreateState(CreateStateRequest request)
    {
        return StatusCode(201, new
        {
            id = await service.CreateStateAsync(request)
        });
    }

    [HttpPut("states/{id:long}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> UpdateState(long id, UpdateStateRequest request)
    {
        return await service.UpdateStateAsync(id, request) ? NoContent() : NotFound();
    }

    [HttpDelete("states/{id:long}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeleteState(long id)
    {
        return await service.DeleteStateAsync(id) ? NoContent() : NotFound();
    }

    [HttpGet("cities")]
    public async Task<IActionResult> GetCity([FromQuery] long? stateId)
    {
        return Ok(await service.GetCityAsync(stateId));
    }

    [HttpPost("cities"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> CreateCity(CreateCityRequest request)
    {
        return StatusCode(201, new
        {
            id = await service.CreateCityAsync(request)
        });
    }

    [HttpPut("cities/{id:long}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> UpdateCity(long id, UpdateCityRequest request)
    {
        return await service.UpdateCityAsync(id, request) ? NoContent() : NotFound();
    }

    [HttpDelete("cities/{id:long}"), Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> DeleteCity(long id)
    {
        return await service.DeleteCityAsync(id) ? NoContent() : NotFound();
    }
}
