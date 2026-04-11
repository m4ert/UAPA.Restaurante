using Microsoft.EntityFrameworkCore;
using Restaurant.Shared.DTOs.Orders;
using Restaurant.Shared.Enums;
using Restaurant.WebApi.Persistence;
using Restaurant.WebApi.Persistence.Entities;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi.Services;

public class OrderService : IOrderService
{
    private readonly AppDbContext _context;

    public OrderService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<OrderResponseDto?> CreateOrderAsync(CreateOrderRequestDto request)
    {
        // Validate table exists
        var table = await _context.Tables.FindAsync(request.TableId);
        if (table == null) return null;

        // Validate all products exist and build details
        var details = new List<OrderDetailEntity>();
        double totalAmount = 0;

        foreach (var item in request.Details)
        {
            var product = await _context.Products.FindAsync(item.ProductId);
            if (product == null) return null;

            var subTotal = item.Price * item.Quantity;
            totalAmount += (double)subTotal;

            details.Add(new OrderDetailEntity
            {
                ProductId = item.ProductId,
                Quantity  = item.Quantity,
                Price     = item.Price,
                SubTotal  = subTotal
            });
        }

        // Create order
        var order = new OrderEntity
        {
            TableId       = request.TableId,
            UserId        = request.UserId,
            TotalAmount   = totalAmount,
            Status        = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
            Stamp         = DateTimeOffset.UtcNow,
            OrderDetails  = details
        };

        // Mark table as occupied
        table.Status = TableStatus.Occupied;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Reload navigation properties for the response
        await _context.Entry(order).Reference(o => o.Table).LoadAsync();
        await _context.Entry(order).Reference(o => o.User).LoadAsync();

        return new OrderResponseDto
        {
            Id            = order.Id,
            TableId       = order.TableId,
            TableName     = order.Table.Name,
            UserId        = order.UserId,
            UserFullName  = order.User.FullName,
            TotalAmount   = order.TotalAmount,
            Status        = order.Status.ToString(),
            PaymentStatus = order.PaymentStatus.ToString(),
            Stamp         = order.Stamp
        };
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

    public async Task<List<PendingOrderResponseDto>> GetKitchenOrdersAsync()
    {
        return await _context.Orders
            .Where(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.InPreparation)
            .Include(o => o.Table)
            .Include(o => o.User)
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Product)
            .OrderBy(o => o.Stamp)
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

    public async Task<bool> UpdateOrderStatusAsync(uint orderId, OrderStatus newStatus)
    {
        var order = await _context.Orders
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order == null) return false;

        // Validate allowed transitions for kitchen
        bool validTransition = (order.Status, newStatus) switch
        {
            (OrderStatus.Pending, OrderStatus.InPreparation) => true,
            (OrderStatus.InPreparation, OrderStatus.Ready)   => true,
            _ => false
        };

        if (!validTransition) return false;

        order.Status = newStatus;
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