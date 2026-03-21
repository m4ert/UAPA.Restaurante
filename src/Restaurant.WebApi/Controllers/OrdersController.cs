using Microsoft.AspNetCore.Mvc;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // /orders/pending
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingOrders()
    {
        var orders = await _orderService.GetPendingOrdersAsync();
        return Ok(orders);
    }

    // /orders/daily-sales
    [HttpGet("daily-sales")]
    public async Task<IActionResult> GetDailySales()
    {
        var sales = await _orderService.GetDailySalesAsync();
        return Ok(sales);
    }
}