using Microsoft.AspNetCore.Mvc;
using Restaurant.Shared.DTOs.Orders;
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

    // POST api/orders — crear nueva orden
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto request)
    {
        if (request.Details == null || request.Details.Count == 0)
            return BadRequest("La orden debe tener al menos un producto.");

        var result = await _orderService.CreateOrderAsync(request);
        if (result == null)
            return BadRequest("No se pudo crear la orden. Verifique la mesa y los productos.");

        return CreatedAtAction(nameof(GetPendingOrders), new { }, result);
    }

    // GET api/orders/pending
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingOrders()
    {
        var orders = await _orderService.GetPendingOrdersAsync();
        return Ok(orders);
    }

    // daily-sales
    [HttpGet("daily-sales")]
    public async Task<IActionResult> GetDailySales()
    {
        var sales = await _orderService.GetDailySalesAsync();
        return Ok(sales);
    }

    // pre-cuenta/{tableId}
    [HttpGet("pre-cuenta/{tableId}")]
    public async Task<IActionResult> GetPreCuenta(uint tableId)
    {
        var preCuenta = await _orderService.GetPreCuentaAsync(tableId);
        if (preCuenta == null) return NotFound("No se encontró un pedido activo para esta mesa.");
        return Ok(preCuenta);
    }

   
    [HttpPut("{orderId}/send-to-kitchen")]
    public async Task<IActionResult> SendToKitchen(uint orderId)
    {
        var result = await _orderService.SendOrderToKitchenAsync(orderId);
        if (!result) return NotFound("No se encontró el pedido o ya fue enviado a cocina.");
        return Ok(new { message = "Pedido enviado a cocina exitosamente." });
    }

    // {orderId}/facturar
    [HttpPut("{orderId}/facturar")]
    public async Task<IActionResult> Facturar(uint orderId)
    {
        var result = await _orderService.FacturarCuentaAsync(orderId);
        if (result == null) return NotFound("No se encontró el pedido o ya fue facturado.");
        return Ok(result);
    }
}