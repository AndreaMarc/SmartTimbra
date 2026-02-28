using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Models.Requests;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class TimeEntryService
{
    private readonly ApplicationDbContext _context;

    public TimeEntryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TimeEntryDto?> CreateTimeEntryAsync(int userId, CreateTimeEntryRequest request)
    {
        // Verifica che l'utente esista
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return null;

        // Verifica badge code
        var isValidBadge = false;
        if (request.BadgeType == "Virtual")
        {
            isValidBadge = user.BadgeCode == request.BadgeCode;
        }
        else if (request.BadgeType == "Physical")
        {
            var physicalBadge = await _context.PhysicalBadges
                .FirstOrDefaultAsync(pb => pb.BadgeCode == request.BadgeCode && pb.UserId == userId && pb.IsActive);
            isValidBadge = physicalBadge != null;
        }

        if (!isValidBadge)
            return null;

        // Previeni timbrature duplicate negli ultimi 60 secondi
        var lastEntry = await _context.TimeEntries
            .Where(te => te.UserId == userId)
            .OrderByDescending(te => te.Timestamp)
            .FirstOrDefaultAsync();

        if (lastEntry != null && (DateTime.UtcNow - lastEntry.Timestamp).TotalSeconds < 60)
            return null;

        var timeEntry = new TimeEntry
        {
            UserId = userId,
            EntryType = request.EntryType,
            Timestamp = DateTime.UtcNow,
            BadgeType = request.BadgeType,
            BadgeCode = request.BadgeCode,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            DeviceInfo = request.DeviceInfo,
            CreatedAt = DateTime.UtcNow
        };

        _context.TimeEntries.Add(timeEntry);
        await _context.SaveChangesAsync();

        // Aggiorna o crea WorkSession
        await UpdateWorkSessionAsync(userId, timeEntry);

        return new TimeEntryDto
        {
            Id = timeEntry.Id,
            UserId = timeEntry.UserId,
            UserFullName = user.FullName,
            EntryType = timeEntry.EntryType,
            Timestamp = timeEntry.Timestamp,
            BadgeType = timeEntry.BadgeType,
            BadgeCode = timeEntry.BadgeCode,
            Latitude = timeEntry.Latitude,
            Longitude = timeEntry.Longitude,
            DeviceInfo = timeEntry.DeviceInfo
        };
    }

    private async Task UpdateWorkSessionAsync(int userId, TimeEntry timeEntry)
    {
        var today = timeEntry.Timestamp.Date;

        if (timeEntry.EntryType == "Entry")
        {
            // Cerca una sessione aperta
            var openSession = await _context.WorkSessions
                .FirstOrDefaultAsync(ws => ws.UserId == userId && ws.Date == today && ws.ExitTime == null);

            if (openSession == null)
            {
                // Crea nuova sessione
                var newSession = new WorkSession
                {
                    UserId = userId,
                    EntryTime = timeEntry.Timestamp,
                    Date = today,
                    CreatedAt = DateTime.UtcNow
                };
                _context.WorkSessions.Add(newSession);
                await _context.SaveChangesAsync();
            }
        }
        else if (timeEntry.EntryType == "Exit")
        {
            // Chiudi la sessione aperta
            var openSession = await _context.WorkSessions
                .FirstOrDefaultAsync(ws => ws.UserId == userId && ws.Date == today && ws.ExitTime == null);

            if (openSession != null)
            {
                openSession.ExitTime = timeEntry.Timestamp;
                openSession.Duration = (int)(timeEntry.Timestamp - openSession.EntryTime).TotalMinutes;
                await _context.SaveChangesAsync();
            }
        }
    }

    public async Task<List<TimeEntryDto>> GetUserTimeEntriesAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.TimeEntries
            .Include(te => te.User)
            .Where(te => te.UserId == userId);

        if (startDate.HasValue)
            query = query.Where(te => te.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(te => te.Timestamp <= endDate.Value);

        var entries = await query
            .OrderByDescending(te => te.Timestamp)
            .ToListAsync();

        return entries.Select(te => new TimeEntryDto
        {
            Id = te.Id,
            UserId = te.UserId,
            UserFullName = te.User.FullName,
            EntryType = te.EntryType,
            Timestamp = te.Timestamp,
            BadgeType = te.BadgeType,
            BadgeCode = te.BadgeCode,
            Latitude = te.Latitude,
            Longitude = te.Longitude,
            DeviceInfo = te.DeviceInfo
        }).ToList();
    }

    public async Task<List<TimeEntryDto>> GetAllTimeEntriesAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        IQueryable<TimeEntry> query = _context.TimeEntries;

        if (startDate.HasValue)
            query = query.Where(te => te.Timestamp >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(te => te.Timestamp <= endDate.Value);

        var entries = await query
            .Include(te => te.User)
            .OrderByDescending(te => te.Timestamp)
            .ToListAsync();

        return entries.Select(te => new TimeEntryDto
        {
            Id = te.Id,
            UserId = te.UserId,
            UserFullName = te.User.FullName,
            EntryType = te.EntryType,
            Timestamp = te.Timestamp,
            BadgeType = te.BadgeType,
            BadgeCode = te.BadgeCode,
            Latitude = te.Latitude,
            Longitude = te.Longitude,
            DeviceInfo = te.DeviceInfo
        }).ToList();
    }

    public async Task<TimeEntryDto?> GetLastTimeEntryAsync(int userId)
    {
        var entry = await _context.TimeEntries
            .Include(te => te.User)
            .Where(te => te.UserId == userId)
            .OrderByDescending(te => te.Timestamp)
            .FirstOrDefaultAsync();

        if (entry == null)
            return null;

        return new TimeEntryDto
        {
            Id = entry.Id,
            UserId = entry.UserId,
            UserFullName = entry.User.FullName,
            EntryType = entry.EntryType,
            Timestamp = entry.Timestamp,
            BadgeType = entry.BadgeType,
            BadgeCode = entry.BadgeCode,
            Latitude = entry.Latitude,
            Longitude = entry.Longitude,
            DeviceInfo = entry.DeviceInfo
        };
    }

    public async Task<List<WorkSessionDto>> GetUserWorkSessionsAsync(int userId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var query = _context.WorkSessions
            .Include(ws => ws.User)
            .Where(ws => ws.UserId == userId);

        if (startDate.HasValue)
            query = query.Where(ws => ws.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(ws => ws.Date <= endDate.Value);

        var sessions = await query
            .OrderByDescending(ws => ws.Date)
            .ToListAsync();

        return sessions.Select(ws => new WorkSessionDto
        {
            Id = ws.Id,
            UserId = ws.UserId,
            UserFullName = ws.User.FullName,
            EntryTime = ws.EntryTime,
            ExitTime = ws.ExitTime,
            Duration = ws.Duration,
            DurationFormatted = ws.DurationFormatted,
            Date = ws.Date,
            IsOpen = ws.IsOpen
        }).ToList();
    }

    public async Task<TimeEntryDto?> ScanAndCreateTimeEntryAsync(string badgeCode, string badgeType, string? deviceInfo)
    {
        // Trova l'utente dal badge code (virtuale o fisico)
        User? user = null;

        // Cerca nei badge virtuali
        user = await _context.Users
            .FirstOrDefaultAsync(u => u.BadgeCode == badgeCode && u.IsActive);

        // Se non trovato, cerca nei badge fisici
        if (user == null)
        {
            var physicalBadge = await _context.PhysicalBadges
                .Include(pb => pb.User)
                .FirstOrDefaultAsync(pb => pb.BadgeCode == badgeCode && pb.IsActive);

            user = physicalBadge?.User;
        }

        if (user == null)
            return null;

        // Previeni timbrature duplicate negli ultimi 60 secondi
        var lastEntry = await _context.TimeEntries
            .Where(te => te.UserId == user.Id)
            .OrderByDescending(te => te.Timestamp)
            .FirstOrDefaultAsync();

        if (lastEntry != null && (DateTime.UtcNow - lastEntry.Timestamp).TotalSeconds < 60)
            return null;

        // Determina automaticamente se è entrata o uscita
        var today = DateTime.UtcNow.Date;
        var openSession = await _context.WorkSessions
            .FirstOrDefaultAsync(ws => ws.UserId == user.Id && ws.Date == today && ws.ExitTime == null);

        string entryType = openSession == null ? "Entry" : "Exit";

        // Crea la timbratura
        var timeEntry = new TimeEntry
        {
            UserId = user.Id,
            EntryType = entryType,
            Timestamp = DateTime.UtcNow,
            BadgeType = badgeType,
            BadgeCode = badgeCode,
            DeviceInfo = deviceInfo,
            CreatedAt = DateTime.UtcNow
        };

        _context.TimeEntries.Add(timeEntry);
        await _context.SaveChangesAsync();

        // Aggiorna o crea WorkSession
        await UpdateWorkSessionAsync(user.Id, timeEntry);

        return new TimeEntryDto
        {
            Id = timeEntry.Id,
            UserId = timeEntry.UserId,
            UserFullName = user.FullName,
            EntryType = timeEntry.EntryType,
            Timestamp = timeEntry.Timestamp,
            BadgeType = timeEntry.BadgeType,
            BadgeCode = timeEntry.BadgeCode,
            DeviceInfo = timeEntry.DeviceInfo
        };
    }
}
