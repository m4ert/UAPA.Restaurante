using Restaurant.WebApi.DTOs.Orders;

namespace Restaurant.WebApi.Services.Interfaces;

public interface IOrderService
{
    Task<List<PendingOrderResponseDto>> GetPendingOrdersAsync();
    Task<List<OrderResponseDto>> GetDailySalesAsync();
}