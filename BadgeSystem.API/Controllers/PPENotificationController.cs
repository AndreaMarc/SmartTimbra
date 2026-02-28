using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/ppe/notifications")]
public class PPENotificationController : BaseApiController
{
    private readonly PPENotificationService _notificationService;

    public PPENotificationController(PPENotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    /// <summary>
    /// Ottiene tutte le notifiche dell'utente corrente
    /// </summary>
    [HttpGet("my")]
    [Authorize]
    public async Task<ActionResult<List<PPENotificationDto>>> GetMyNotifications(
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int? limit = null)
    {
        var userId = CurrentUserId;
        return await ExecuteAsync(() => _notificationService.GetUserNotificationsAsync(userId, unreadOnly, limit));
    }

    /// <summary>
    /// Ottiene il summary delle notifiche dell'utente corrente
    /// </summary>
    [HttpGet("summary")]
    [Authorize]
    public async Task<ActionResult<NotificationSummaryDto>> GetSummary()
    {
        var userId = CurrentUserId;
        return await ExecuteAsync(() => _notificationService.GetUserNotificationSummaryAsync(userId));
    }

    /// <summary>
    /// Ottiene tutte le notifiche di un utente specifico (Admin/Manager)
    /// </summary>
    [HttpGet("user/{userId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<PPENotificationDto>>> GetUserNotifications(
        int userId,
        [FromQuery] bool unreadOnly = false,
        [FromQuery] int? limit = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _notificationService.GetUserNotificationsAsync(userId, unreadOnly, limit));
    }

    /// <summary>
    /// Crea una nuova notifica (Admin/Manager)
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPENotificationDto>> Create([FromBody] CreatePPENotificationDto dto)
    {
        EnsureIsAdminOrManager();
        var notification = await _notificationService.CreateNotificationAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = notification.Id }, notification);
    }

    /// <summary>
    /// Ottiene dettagli di una notifica specifica
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<PPENotificationDto>> GetById(int id)
    {
        var userId = CurrentUserId;
        var isAdminOrManager = IsAdminOrManager;

        var notifications = await _notificationService.GetUserNotificationsAsync(userId, false, null);
        var notification = notifications.FirstOrDefault(n => n.Id == id);

        if (notification == null)
        {
            if (isAdminOrManager)
            {
                // Admin/Manager può vedere tutte le notifiche
                // Questo è un fallback, ma in produzione sarebbe meglio un metodo dedicato
                return NotFound(new { message = "Notification not found" });
            }
            return NotFound(new { message = "Notification not found" });
        }

        return Ok(notification);
    }

    /// <summary>
    /// Segna una notifica come letta
    /// </summary>
    [HttpPost("{id}/read")]
    [Authorize]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = CurrentUserId;
        await _notificationService.MarkAsReadAsync(id, userId);
        return Ok(new { message = "Notification marked as read" });
    }

    /// <summary>
    /// Segna tutte le notifiche dell'utente come lette
    /// </summary>
    [HttpPost("read-all")]
    [Authorize]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = CurrentUserId;
        await _notificationService.MarkAllAsReadAsync(userId);
        return Ok(new { message = "All notifications marked as read" });
    }

    /// <summary>
    /// Elimina una notifica
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = CurrentUserId;
        await _notificationService.DeleteNotificationAsync(id, userId);
        return Ok(new { message = "Notification deleted successfully" });
    }

    /// <summary>
    /// Elimina le notifiche vecchie (Admin)
    /// </summary>
    [HttpDelete("cleanup")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CleanupOldNotifications([FromQuery] int daysOld = 90)
    {
        EnsureIsAdmin();
        await _notificationService.DeleteOldNotificationsAsync(daysOld);
        return Ok(new { message = $"Notifications older than {daysOld} days deleted successfully" });
    }
}
