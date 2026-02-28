using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class PPENotificationService
{
    private readonly ApplicationDbContext _context;

    public PPENotificationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<PPENotificationDto>> GetUserNotificationsAsync(int userId, bool unreadOnly = false, int? limit = null)
    {
        var query = _context.PPENotifications
            .Include(n => n.User)
            .Include(n => n.PPEItem)
            .Include(n => n.PPEAssignment)
            .Include(n => n.PPERequest)
            .Where(n => n.UserId == userId || n.UserId == null) // User specific or broadcast
            .AsQueryable();

        if (unreadOnly)
            query = query.Where(n => !n.IsRead);

        query = query.OrderByDescending(n => n.CreatedAt);

        if (limit.HasValue)
            query = query.Take(limit.Value);

        var notifications = await query.ToListAsync();

        return notifications.Select(MapNotificationToDto).ToList();
    }

    public async Task<NotificationSummaryDto> GetUserNotificationSummaryAsync(int userId)
    {
        var notifications = await _context.PPENotifications
            .Where(n => n.UserId == userId || n.UserId == null)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        var unreadNotifications = notifications.Where(n => !n.IsRead).ToList();

        return new NotificationSummaryDto
        {
            TotalCount = notifications.Count,
            UnreadCount = unreadNotifications.Count,
            HighPriorityCount = unreadNotifications.Count(n => n.Priority == "High"),
            RecentNotifications = notifications
                .Take(10)
                .Select(MapNotificationToDto)
                .ToList()
        };
    }

    public async Task<PPENotificationDto> CreateNotificationAsync(CreatePPENotificationDto dto)
    {
        var notification = new PPENotification
        {
            Type = dto.Type,
            UserId = dto.UserId,
            Message = dto.Message,
            Priority = dto.Priority,
            PPEItemId = dto.PPEItemId,
            PPEAssignmentId = dto.PPEAssignmentId,
            PPERequestId = dto.PPERequestId,
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.PPENotifications.Add(notification);
        await _context.SaveChangesAsync();

        // Reload with includes
        var created = await _context.PPENotifications
            .Include(n => n.User)
            .Include(n => n.PPEItem)
            .Include(n => n.PPEAssignment)
            .Include(n => n.PPERequest)
            .FirstOrDefaultAsync(n => n.Id == notification.Id);

        return MapNotificationToDto(created!);
    }

    public async Task<bool> MarkAsReadAsync(int notificationId, int userId)
    {
        var notification = await _context.PPENotifications
            .FirstOrDefaultAsync(n => n.Id == notificationId &&
                                     (n.UserId == userId || n.UserId == null));

        if (notification == null)
            return false;

        if (notification.IsRead)
            return true;

        notification.IsRead = true;
        notification.ReadAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> MarkAllAsReadAsync(int userId)
    {
        var notifications = await _context.PPENotifications
            .Where(n => (n.UserId == userId || n.UserId == null) && !n.IsRead)
            .ToListAsync();

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return notifications.Count;
    }

    public async Task<bool> DeleteNotificationAsync(int notificationId, int userId)
    {
        var notification = await _context.PPENotifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification == null)
            return false;

        _context.PPENotifications.Remove(notification);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<int> DeleteOldNotificationsAsync(int daysOld = 90)
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-daysOld);

        var oldNotifications = await _context.PPENotifications
            .Where(n => n.CreatedAt < cutoffDate && n.IsRead)
            .ToListAsync();

        _context.PPENotifications.RemoveRange(oldNotifications);
        await _context.SaveChangesAsync();

        return oldNotifications.Count;
    }

    private PPENotificationDto MapNotificationToDto(PPENotification notification)
    {
        return new PPENotificationDto
        {
            Id = notification.Id,
            Type = notification.Type,
            UserId = notification.UserId,
            UserFullName = notification.User?.FullName,
            Message = notification.Message,
            IsRead = notification.IsRead,
            CreatedAt = notification.CreatedAt,
            ReadAt = notification.ReadAt,
            Priority = notification.Priority,
            PPEItemId = notification.PPEItemId,
            PPEItemSerialNumber = notification.PPEItem?.SerialNumber,
            PPEAssignmentId = notification.PPEAssignmentId,
            PPERequestId = notification.PPERequestId,
            PPERequestTicketNumber = notification.PPERequest?.TicketNumber
        };
    }
}
