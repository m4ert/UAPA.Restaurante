using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.Enums;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // POST api/orders — Server, Cashier, Administrator
    [HttpPost]
    [Authorize(Roles = "Server,Cashier,Administrator")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto request)
    {
        if (request.Details == null || request.Details.Count == 0)
            return BadRequest("La orden debe tener al menos un producto.");

        var result = await _orderService.CreateOrderAsync(request);
        if (result == null)
            return BadRequest("No se pudo crear la orden. Verifique la mesa y los productos.");

        return CreatedAtAction(nameof(GetPendingOrders), new { }, result);
    }

    // GET api/orders/pending — all authenticated roles
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingOrders()
    {
        var orders = await _orderService.GetPendingOrdersAsync();
        return Ok(orders);
    }

    // GET api/orders/kitchen — KitchenStaff and Administrator
    [HttpGet("kitchen")]
    [Authorize(Roles = "KitchenStaff,Administrator")]
    public async Task<IActionResult> GetKitchenOrders()
    {
        var orders = await _orderService.GetKitchenOrdersAsync();
        return Ok(orders);
    }

    // daily-sales
    [HttpGet("daily-sales")]
    [Authorize(Roles = "Cashier,Administrator")]
    public async Task<IActionResult> GetDailySales()
    {
        var sales = await _orderService.GetDailySalesAsync();
        return Ok(sales);
    }

    // pre-cuenta/{tableId}
    [HttpGet("pre-cuenta/{tableId}")]
    [Authorize(Roles = "Server,Cashier,Administrator")]
    public async Task<IActionResult> GetPreCuenta(uint tableId)
    {
        var preCuenta = await _orderService.GetPreCuentaAsync(tableId);
        if (preCuenta == null) return NotFound("No se encontró un pedido activo para esta mesa.");
        return Ok(preCuenta);
    }

    // PUT api/orders/{orderId}/send-to-kitchen — Server, Administrator
    [HttpPut("{orderId}/send-to-kitchen")]
    [Authorize(Roles = "Server,Administrator")]
    public async Task<IActionResult> SendToKitchen(uint orderId)
    {
        var result = await _orderService.SendOrderToKitchenAsync(orderId);
        if (!result) return NotFound("No se encontró el pedido o ya fue enviado a cocina.");
        return Ok(new { message = "Pedido enviado a cocina exitosamente." });
    }

    // PUT api/orders/{orderId}/status — KitchenStaff and Administrator
    [HttpPut("{orderId}/status")]
    [Authorize(Roles = "KitchenStaff,Administrator")]
    public async Task<IActionResult> UpdateOrderStatus(uint orderId, [FromBody] UpdateOrderStatusRequestDto request)
    {
        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var newStatus))
            return BadRequest("Estado de pedido no válido.");

        var result = await _orderService.UpdateOrderStatusAsync(orderId, newStatus);
        if (!result) return BadRequest("Transición de estado no permitida o pedido no encontrado.");
        return Ok(new { message = $"Estado actualizado a {newStatus}." });
    }

    // PUT api/orders/{orderId}/facturar — Cashier, Administrator
    [HttpPut("{orderId}/facturar")]
    [Authorize(Roles = "Cashier,Administrator")]
    public async Task<IActionResult> Facturar(uint orderId)
    {
        var result = await _orderService.FacturarCuentaAsync(orderId);
        if (result == null) return NotFound("No se encontró el pedido o ya fue facturado.");
        return Ok(result);
    }
}