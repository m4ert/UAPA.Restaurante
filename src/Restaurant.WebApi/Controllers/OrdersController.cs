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

    // GET /api/orders/pending
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingOrders()
    {
        var orders = await _orderService.GetPendingOrdersAsync();
        return Ok(orders);
    }

    // GET /api/orders/daily-sales
    [HttpGet("daily-sales")]
    public async Task<IActionResult> GetDailySales()
    {
        var sales = await _orderService.GetDailySalesAsync();
        return Ok(sales);
    }

    // GET /api/orders/pre-cuenta/{tableId}
    [HttpGet("pre-cuenta/{tableId}")]
    public async Task<IActionResult> GetPreCuenta(uint tableId)
    {
        var preCuenta = await _orderService.GetPreCuentaAsync(tableId);
        if (preCuenta == null) return NotFound("No se encontró un pedido activo para esta mesa.");
        return Ok(preCuenta);
    }

    // PUT /api/orders/{orderId}/send-to-kitchen
    [HttpPut("{orderId}/send-to-kitchen")]
    public async Task<IActionResult> SendToKitchen(uint orderId)
    {
        var result = await _orderService.SendOrderToKitchenAsync(orderId);
        if (!result) return NotFound("No se encontró el pedido o ya fue enviado a cocina.");
        return Ok(new { message = "Pedido enviado a cocina exitosamente." });
    }

    // PUT /api/orders/{orderId}/facturar
    [HttpPut("{orderId}/facturar")]
    public async Task<IActionResult> Facturar(uint orderId)
    {
        var result = await _orderService.FacturarCuentaAsync(orderId);
        if (result == null) return NotFound("No se encontró el pedido o ya fue facturado.");
        return Ok(result);
    }
}