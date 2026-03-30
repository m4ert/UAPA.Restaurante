using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.Enums;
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

    public async Task<PreCuentaResponseDto?> GetPreCuentaAsync(uint tableId)
    {
        var order = await _context.Orders
            .Where(o => o.TableId == tableId &&
                   (o.Status == OrderStatus.Pending || o.Status == OrderStatus.InPreparation))
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .FirstOrDefaultAsync();

        if (order == null) return null;

        var subTotal = order.OrderDetails.Sum(od => od.SubTotal);
        var itbis = Math.Round(subTotal * 0.18m, 2);
        var propina = Math.Round(subTotal * 0.10m, 2);
        var total = subTotal + itbis + propina;

        return new PreCuentaResponseDto
        {
            OrderId = order.Id,
            TableName = order.Table.Name,
            WaiterName = order.User.FullName,
            Stamp = order.Stamp,
            Details = order.OrderDetails.Select(od => new PreCuentaDetailDto
            {
                ProductName = od.Product.Name,
                Quantity = od.Quantity,
                Price = od.Price,
                SubTotal = od.SubTotal
            }).ToList(),
            SubTotal = subTotal,
            Itbis = itbis,
            Propina = propina,
            Total = total
        };
    }

    public async Task<bool> SendOrderToKitchenAsync(uint orderId)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId && o.Status == OrderStatus.Pending);

        if (order == null) return false;

        order.Status = OrderStatus.InPreparation;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<OrderResponseDto?> FacturarCuentaAsync(uint orderId)
    {
        var order = await _context.Orders
            .Include(o => o.Table)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == orderId &&
                o.PaymentStatus == PaymentStatus.Pending);

        if (order == null) return null;

        order.PaymentStatus = PaymentStatus.Paid;
        order.Status = OrderStatus.Completed;
        order.Table.Status = TableStatus.Available;

        await _context.SaveChangesAsync();

        return new OrderResponseDto
        {
            Id = order.Id,
            TableId = order.TableId,
            TableName = order.Table.Name,
            UserId = order.UserId,
            UserFullName = order.User.FullName,
            TotalAmount = order.TotalAmount,
            Status = order.Status.ToString(),
            PaymentStatus = order.PaymentStatus.ToString(),
            Stamp = order.Stamp
        };
    }
}