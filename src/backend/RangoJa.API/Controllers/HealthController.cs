using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.API.Controllers;


[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly IHealthService _healthService;

    public HealthController(IHealthService healthService)
    {
        _healthService = healthService;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            Application = "RangoJa",
            Status = "Running"
        });
    }

    [HttpPost("database")]
    public ActionResult<HealthTestResponse> Insert([FromBody] HealthTestRequest request)
    {
        var result = _healthService.Insert(request);

        return Ok(result);
    }

    [HttpGet("database")]
    public ActionResult<IEnumerable<HealthTestResponse>> GetDatabase()
    {
        var result = _healthService.GetAll();

        return Ok(result);
    }
}