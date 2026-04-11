using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.Enums;

namespace Restaurant.WebApi.Services.Interfaces;

public interface IOrderService
{
    Task<List<PendingOrderResponseDto>> GetPendingOrdersAsync();
    Task<List<PendingOrderResponseDto>> GetKitchenOrdersAsync();
    Task<List<OrderResponseDto>> GetDailySalesAsync();
    Task<OrderResponseDto?> CreateOrderAsync(CreateOrderRequestDto request);
    Task<PreCuentaResponseDto?> GetPreCuentaAsync(uint tableId);
    Task<bool> SendOrderToKitchenAsync(uint orderId);
    Task<OrderResponseDto?> FacturarCuentaAsync(uint orderId);
    Task<bool> UpdateOrderStatusAsync(uint orderId, OrderStatus newStatus);
}