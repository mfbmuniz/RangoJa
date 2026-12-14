using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using RangoJa.Contracts.Requests;
using RangoJa.Contracts.Responses;
using RangoJa.Core.Interfaces.Services;

namespace RangoJa.API.Controllers;

[ApiController]
[Route("api/database")]
[ApiExplorerSettings(GroupName = null)]
public class DatabaseExplorerController : ControllerBase
{
    private readonly IDatabaseExplorerService _service;

    private readonly IWebHostEnvironment _environment;

    public DatabaseExplorerController(
        IDatabaseExplorerService service,
        IWebHostEnvironment environment)
    {
        _service = service;

        _environment = environment;
    }

    [HttpGet("tables")]
    public ActionResult<IEnumerable<string>> GetTables()
    {
        if (!_environment.IsDevelopment())
        {
            return NotFound();
        }

        return Ok(_service.GetTables());
    }

    [HttpGet("schema/{tableName}")]
    public ActionResult<IEnumerable<DatabaseColumnResponse>>
        GetTableSchema(string tableName)
    {
        if (!_environment.IsDevelopment())
        {
            return NotFound();
        }

        var result = _service
            .GetTableSchema(tableName)
            .ToList();

        if (result.Count == 0)
        {
            return NotFound(new
            {
                Message = "Table not found.",
                TableName = tableName
            });
        }

        return Ok(result);
    }

    [HttpPost("query")]
    public ActionResult<SqlQueryResponse> ExecuteQuery(
        [FromBody] SqlQueryRequest request)
    {
        if (!_environment.IsDevelopment())
        {
            return NotFound();
        }

        try
        {
            var result = _service.ExecuteQuery(
                request.Sql);

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new
            {
                Message = "Error executing SQL query.",
                Error = ex.Message
            });
        }
    }
}