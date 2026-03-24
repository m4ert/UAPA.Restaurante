using Restaurant.Shared.Enums;

namespace Restaurant.Shared.DTOs.Notifications;

public class NotificationResponseDto
{
    public required string Message { get; set; }
    public NotificationLevel Level { get; set; }
}
