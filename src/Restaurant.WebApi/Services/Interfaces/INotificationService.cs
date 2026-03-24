using Restaurant.Shared.DTOs.Notifications;

namespace Restaurant.WebApi.Services.Interfaces;

public interface INotificationService
{
    Task<List<NotificationResponseDto>> GetSystemNotificationsAsync();
}