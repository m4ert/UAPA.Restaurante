using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.WebApi.Services.Interfaces;

namespace Restaurant.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // GET api/notifications
    [HttpGet]
    public async Task<IActionResult> GetSystemNotifications()
    {
        var notifications = await _notificationService.GetSystemNotificationsAsync();
        return Ok(notifications);
    }
}