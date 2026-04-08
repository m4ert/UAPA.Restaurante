using Restaurant.Shared.DTOs.Orders;

namespace Restaurant.WebApi.Services.Interfaces;

public interface IOrderService
{
    Task<List<PendingOrderResponseDto>> GetPendingOrdersAsync();
    Task<List<OrderResponseDto>> GetDailySalesAsync();
    Task<OrderResponseDto?> CreateOrderAsync(CreateOrderRequestDto request);
    Task<PreCuentaResponseDto?> GetPreCuentaAsync(uint tableId);
    Task<bool> SendOrderToKitchenAsync(uint orderId);
    Task<OrderResponseDto?> FacturarCuentaAsync(uint orderId);
}