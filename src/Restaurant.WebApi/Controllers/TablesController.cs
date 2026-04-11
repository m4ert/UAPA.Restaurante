using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TablesController : ControllerBase
{
    private readonly ITableService _tableService;

    public TablesController(ITableService tableService)
    {
        _tableService = tableService;
    }

    // GET api/tables — all authenticated users
    [HttpGet]
    public async Task<IActionResult> GetAllTables()
    {
        var tables = await _tableService.GetAllTablesAsync();
        return Ok(tables);
    }

    // GET api/tables/occupied
    [HttpGet("occupied")]
    public async Task<IActionResult> GetOccupiedTables()
    {
        var tables = await _tableService.GetOccupiedTablesAsync();
        return Ok(tables);
    }

    // POST api/tables/reset-count — Administrator only
    [HttpPost("reset-count")]
    [Authorize(Roles = "Administrator")]
    public async Task<IActionResult> ResetTableCount([FromBody] ResetTableCountRequest request)
    {
        if (request.Count < 1)
            return BadRequest("La cantidad de mesas debe ser al menos 1.");

        var (success, message) = await _tableService.ResetTableCountAsync(request.Count);
        return success ? Ok(new { message }) : BadRequest(new { message });
    }
}

public record ResetTableCountRequest(int Count);