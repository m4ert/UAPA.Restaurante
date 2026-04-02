using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.DTOs.Reports;
using Restaurant.Shared.Enums;
using Restaurant.WebApi.Mappers;
using Restaurant.WebApi.Persistence;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FinancialReportController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<FinancialReportResponse>> GetReport([FromQuery] FinancialReportRequest request)
    {
        var query = context.Orders
            .Where(o => o.PaymentStatus == PaymentStatus.Paid || o.Status == OrderStatus.Completed);

        if (request.FechaInicio.HasValue)
        {
            var start = DateTime.SpecifyKind(request.FechaInicio.Value.Date, DateTimeKind.Utc);
            query = query.Where(o => o.Stamp >= start);
        }

        if (request.FechaFin.HasValue)
        {
            var end = DateTime.SpecifyKind(request.FechaFin.Value.Date.AddDays(1), DateTimeKind.Utc);
            query = query.Where(o => o.Stamp < end);
        }

        var groupedData = await query
            .GroupBy(o => o.Stamp.Date)
            .Select(g => new
            {
                Date = g.Key,
                Total = g.Sum(o => o.TotalAmount)
            })
            .OrderBy(x => x.Date)
            .ToListAsync();

        var reportItems = groupedData
            .Select(x => FinancialReportMapper.ToDailyItem(x.Date, x.Total))
            .ToList();

        return new FinancialReportResponse(reportItems);
    }
}
