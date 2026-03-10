using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MikePhones.Application.DTOs.Notifications;
using MikePhones.Application.Interfaces.Services;

namespace MikePhones.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class NotificationsController(INotificationService notificationService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotificationDto>>> GetRecent([FromQuery] int count = 50, CancellationToken cancellationToken = default)
    {
        var notifications = await notificationService.GetRecentAsync(count, cancellationToken);
        return Ok(notifications);
    }

    [HttpPatch("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id, CancellationToken cancellationToken)
    {
        var updated = await notificationService.MarkReadAsync(id, cancellationToken);
        return updated ? NoContent() : NotFound();
    }
}
