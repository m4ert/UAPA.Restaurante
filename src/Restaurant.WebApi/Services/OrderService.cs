using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.Enums;
using Restaurant.WebApi.DTOs.Orders;
using Restaurant.WebApi.Persistence;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    // GET /api/orders/pending — Pedidos con status Pending
    public async Task<List<PendingOrderResponseDto>> GetPendingOrdersAsync()
    {
        return await _context.Orders
            .Where(o => o.Status == OrderStatus.Pending)
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .Select(o => new PendingOrderResponseDto
            {
                Id = o.Id,
                TableName = o.Table.Name,
                WaiterName = o.User.FullName,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                Stamp = o.Stamp,
                Details = o.OrderDetails.Select(od => new PendingOrderDetailDto
                {
                    ProductName = od.Product.Name,
                    Quantity = od.Quantity,
                    Price = od.Price,
                    SubTotal = od.SubTotal
                }).ToList()
            })
            .ToListAsync();
    }

    // GET /api/orders/daily-sales — Ventas del día actual (UTC)
    public async Task<List<OrderResponseDto>> GetDailySalesAsync()
    {
        var today = DateTimeOffset.UtcNow.Date;

        return await _context.Orders
            .Where(o => o.Stamp.Date == today && o.PaymentStatus == PaymentStatus.Paid)
            .Include(o => o.Table)
            .Include(o => o.User)
            .Select(o => new OrderResponseDto
            {
                Id = o.Id,
                TableId = o.TableId,
                TableName = o.Table.Name,
                UserId = o.UserId,
                UserFullName = o.User.FullName,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString(),
                PaymentStatus = o.PaymentStatus.ToString(),
                Stamp = o.Stamp
            })
            .ToListAsync();
    }
}