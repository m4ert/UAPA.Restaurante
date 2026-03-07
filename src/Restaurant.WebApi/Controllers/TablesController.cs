using Microsoft.AspNetCore.Mvc;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TablesController : ControllerBase
{
    private readonly ITableService _tableService;

    public TablesController(ITableService tableService)
    {
        _tableService = tableService;
    }

    // GET /api/tables
    [HttpGet]
    public async Task<IActionResult> GetAllTables()
    {
        var tables = await _tableService.GetAllTablesAsync();
        return Ok(tables);
    }

    // GET /api/tables/occupied
    [HttpGet("occupied")]
    public async Task<IActionResult> GetOccupiedTables()
    {
        var tables = await _tableService.GetOccupiedTablesAsync();
        return Ok(tables);
    }
}