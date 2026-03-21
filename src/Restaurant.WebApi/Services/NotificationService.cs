using Restaurant.Shared.DTOs.Notifications;
using Restaurant.Shared.Enums;
using Restaurant.WebApi.Persistence;
using Restaurant.WebApi.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Restaurant.WebApi.Services;

public class NotificationService : INotificationService
{
    private readonly AppDbContext _context;

    public NotificationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<NotificationResponseDto>> GetSystemNotificationsAsync()
    {
        var notifications = new List<NotificationResponseDto>();

        // Mesas ocupadas sin pedidos activos
        var tablesWithoutOrders = await _context.Tables
            .Where(t => t.Status == TableStatus.Occupied)
            .Where(t => !t.Orders.Any(o => o.Status == OrderStatus.Pending || o.Status == OrderStatus.InPreparation))
            .CountAsync();

        if (tablesWithoutOrders > 0)
            notifications.Add(new NotificationResponseDto
            {
                Message = $"Hay {tablesWithoutOrders} mesa(s) ocupadas sin pedidos activos.",
                Level = NotificationLevel.Warning
            });

        // Pedidos pendientes sin atender
        var pendingOrders = await _context.Orders
            .Where(o => o.Status == OrderStatus.Pending)
            .CountAsync();

        if (pendingOrders > 0)
            notifications.Add(new NotificationResponseDto
            {
                Message = $"Hay {pendingOrders} pedido(s) pendiente(s) sin atender.",
                Level = NotificationLevel.Info
            });

        // Productos sin stock
        var outOfStock = await _context.Products
            .Where(p => p.Quantity == 0)
            .CountAsync();

        if (outOfStock > 0)
            notifications.Add(new NotificationResponseDto
            {
                Message = $"Hay {outOfStock} producto(s) sin stock.",
                Level = NotificationLevel.Error
            });

        if (notifications.Count == 0)
            notifications.Add(new NotificationResponseDto
            {
                Message = "Todo está en orden. No hay avisos del sistema.",
                Level = NotificationLevel.Success
            });

        return notifications;
    }
}