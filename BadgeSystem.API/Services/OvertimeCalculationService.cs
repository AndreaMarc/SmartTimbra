using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class OvertimeCalculationService
{
    private readonly ApplicationDbContext _context;
    private readonly WorkScheduleService _scheduleService;
    private readonly HRSettingsService _hrSettingsService;

    public OvertimeCalculationService(
        ApplicationDbContext context,
        WorkScheduleService scheduleService,
        HRSettingsService hrSettingsService)
    {
        _context = context;
        _scheduleService = scheduleService;
        _hrSettingsService = hrSettingsService;
    }

    public async Task<OvertimeRecordDto?> CalculateOvertimeForDateAsync(int userId, DateTime date)
    {
        var settings = await _hrSettingsService.GetSettingsAsync();
        if (!settings.IsEnabled)
            return null;

        // Get user's active schedule for this date
        var schedule = await _scheduleService.GetActiveScheduleForUserAsync(userId, date);
        if (schedule == null)
            return null; // No schedule defined for user

        // Get day of week (1=Monday, 7=Sunday)
        var dayOfWeek = (int)date.DayOfWeek;
        if (dayOfWeek == 0) dayOfWeek = 7; // Sunday

        // Find rule for this day
        var rule = schedule.Rules.FirstOrDefault(r => r.DayOfWeek == dayOfWeek);
        if (rule == null || !rule.IsWorkingDay)
            return null; // Not a working day

        // Get work session for this date
        var session = await _context.WorkSessions
            .FirstOrDefaultAsync(ws => ws.UserId == userId && ws.Date == date.Date);

        if (session == null)
        {
            // User didn't work this day - create negative overtime record
            var absentRecord = new OvertimeRecord
            {
                UserId = userId,
                Date = date.Date,
                ExpectedMinutes = (int)(rule.ExpectedHours * 60),
                ActualMinutes = 0,
                OvertimeMinutes = -(int)(rule.ExpectedHours * 60),
                IsApproved = false
            };

            // Check if record already exists
            var existing = await _context.OvertimeRecords
                .FirstOrDefaultAsync(or => or.UserId == userId && or.Date == date.Date);

            if (existing != null)
            {
                existing.ExpectedMinutes = absentRecord.ExpectedMinutes;
                existing.ActualMinutes = absentRecord.ActualMinutes;
                existing.OvertimeMinutes = absentRecord.OvertimeMinutes;
            }
            else
            {
                _context.OvertimeRecords.Add(absentRecord);
            }

            await _context.SaveChangesAsync();

            return await GetOvertimeRecordAsync(userId, date.Date);
        }

        // Calculate expected and actual minutes
        int expectedMinutes = (int)(rule.ExpectedHours * 60);
        int actualMinutes = session.Duration ?? 0;

        // Calculate overtime (can be negative)
        int overtimeMinutes = actualMinutes - expectedMinutes;

        // Apply threshold: ignore small differences
        if (Math.Abs(overtimeMinutes) <= settings.OvertimeThresholdMinutes)
        {
            overtimeMinutes = 0;
        }

        // Create or update overtime record
        var record = await _context.OvertimeRecords
            .FirstOrDefaultAsync(or => or.UserId == userId && or.Date == date.Date);

        if (record != null)
        {
            record.ExpectedMinutes = expectedMinutes;
            record.ActualMinutes = actualMinutes;
            record.OvertimeMinutes = overtimeMinutes;
        }
        else
        {
            record = new OvertimeRecord
            {
                UserId = userId,
                Date = date.Date,
                ExpectedMinutes = expectedMinutes,
                ActualMinutes = actualMinutes,
                OvertimeMinutes = overtimeMinutes,
                IsApproved = false
            };
            _context.OvertimeRecords.Add(record);
        }

        await _context.SaveChangesAsync();

        return await GetOvertimeRecordAsync(userId, date.Date);
    }

    public async Task<List<OvertimeRecordDto>> CalculateBatchOvertimeAsync(
        List<int>? userIds,
        int? departmentId,
        DateTime startDate,
        DateTime endDate)
    {
        var users = _context.Users.AsQueryable();

        if (userIds != null && userIds.Any())
            users = users.Where(u => userIds.Contains(u.Id));

        if (departmentId.HasValue)
            users = users.Where(u => u.DepartmentId == departmentId.Value);

        var userList = await users.Where(u => u.IsActive).ToListAsync();

        var results = new List<OvertimeRecordDto>();

        for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
        {
            foreach (var user in userList)
            {
                var record = await CalculateOvertimeForDateAsync(user.Id, date);
                if (record != null)
                {
                    results.Add(record);
                }
            }
        }

        return results;
    }

    public async Task<List<OvertimeRecordDto>> GetUserOvertimeRecordsAsync(
        int userId,
        DateTime? startDate = null,
        DateTime? endDate = null,
        bool? approvedOnly = null)
    {
        var query = _context.OvertimeRecords
            .Include(or => or.User)
            .ThenInclude(u => u.Department)
            .Include(or => or.ApprovedBy)
            .Where(or => or.UserId == userId);

        if (startDate.HasValue)
            query = query.Where(or => or.Date >= startDate.Value.Date);

        if (endDate.HasValue)
            query = query.Where(or => or.Date <= endDate.Value.Date);

        if (approvedOnly.HasValue)
            query = query.Where(or => or.IsApproved == approvedOnly.Value);

        var records = await query
            .OrderByDescending(or => or.Date)
            .ToListAsync();

        return records.Select(MapToDto).ToList();
    }

    public async Task<List<OvertimeRecordDto>> GetDepartmentOvertimeRecordsAsync(
        int departmentId,
        DateTime? startDate = null,
        DateTime? endDate = null)
    {
        var query = _context.OvertimeRecords
            .Include(or => or.User)
            .ThenInclude(u => u.Department)
            .Include(or => or.ApprovedBy)
            .Where(or => or.User.DepartmentId == departmentId);

        if (startDate.HasValue)
            query = query.Where(or => or.Date >= startDate.Value.Date);

        if (endDate.HasValue)
            query = query.Where(or => or.Date <= endDate.Value.Date);

        var records = await query
            .OrderByDescending(or => or.Date)
            .ThenBy(or => or.User.LastName)
            .ThenBy(or => or.User.FirstName)
            .ToListAsync();

        return records.Select(MapToDto).ToList();
    }

    public async Task<List<OvertimeRecordDto>> GetPendingApprovalsAsync(int? departmentId = null)
    {
        var query = _context.OvertimeRecords
            .Include(or => or.User)
            .ThenInclude(u => u.Department)
            .Include(or => or.ApprovedBy)
            .Where(or => !or.IsApproved && or.OvertimeMinutes > 0); // Only positive overtime

        if (departmentId.HasValue)
            query = query.Where(or => or.User.DepartmentId == departmentId.Value);

        var records = await query
            .OrderBy(or => or.Date)
            .ThenBy(or => or.User.LastName)
            .ThenBy(or => or.User.FirstName)
            .ToListAsync();

        return records.Select(MapToDto).ToList();
    }

    public async Task<List<OvertimeRecordDto>> ApproveOvertimeAsync(List<int> recordIds, int approvedById, string? notes = null)
    {
        var records = await _context.OvertimeRecords
            .Where(or => recordIds.Contains(or.Id))
            .ToListAsync();

        foreach (var record in records)
        {
            record.IsApproved = true;
            record.ApprovedById = approvedById;
            record.ApprovedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(notes))
                record.Notes = notes;
        }

        await _context.SaveChangesAsync();

        // Reload with includes
        var updated = await _context.OvertimeRecords
            .Include(or => or.User)
            .ThenInclude(u => u.Department)
            .Include(or => or.ApprovedBy)
            .Where(or => recordIds.Contains(or.Id))
            .ToListAsync();

        return updated.Select(MapToDto).ToList();
    }

    public async Task<List<OvertimeSummaryDto>> GetOvertimeSummaryAsync(
        DateTime startDate,
        DateTime endDate,
        int? departmentId = null)
    {
        var query = _context.OvertimeRecords
            .Include(or => or.User)
            .ThenInclude(u => u.Department)
            .Where(or => or.Date >= startDate.Date && or.Date <= endDate.Date);

        if (departmentId.HasValue)
            query = query.Where(or => or.User.DepartmentId == departmentId.Value);

        var records = await query.ToListAsync();

        var summary = records
            .GroupBy(or => new { or.UserId, or.User.FullName, DepartmentName = or.User.Department?.Name })
            .Select(g => new OvertimeSummaryDto
            {
                UserId = g.Key.UserId,
                UserFullName = g.Key.FullName,
                DepartmentName = g.Key.DepartmentName,
                TotalOvertimeMinutes = g.Sum(or => or.OvertimeMinutes),
                TotalOvertimeHours = Math.Round((decimal)g.Sum(or => or.OvertimeMinutes) / 60, 2),
                ApprovedOvertimeMinutes = g.Where(or => or.IsApproved).Sum(or => or.OvertimeMinutes),
                PendingOvertimeMinutes = g.Where(or => !or.IsApproved && or.OvertimeMinutes > 0).Sum(or => or.OvertimeMinutes),
                RecordCount = g.Count()
            })
            .OrderByDescending(s => s.TotalOvertimeMinutes)
            .ToList();

        return summary;
    }

    private async Task<OvertimeRecordDto?> GetOvertimeRecordAsync(int userId, DateTime date)
    {
        var record = await _context.OvertimeRecords
            .Include(or => or.User)
            .ThenInclude(u => u.Department)
            .Include(or => or.ApprovedBy)
            .FirstOrDefaultAsync(or => or.UserId == userId && or.Date == date.Date);

        return record != null ? MapToDto(record) : null;
    }

    private OvertimeRecordDto MapToDto(OvertimeRecord record)
    {
        return new OvertimeRecordDto
        {
            Id = record.Id,
            UserId = record.UserId,
            UserFullName = record.User.FullName,
            Date = record.Date,
            ExpectedMinutes = record.ExpectedMinutes,
            ActualMinutes = record.ActualMinutes,
            OvertimeMinutes = record.OvertimeMinutes,
            OvertimeHours = Math.Round((decimal)record.OvertimeMinutes / 60, 2),
            IsApproved = record.IsApproved,
            ApprovedById = record.ApprovedById,
            ApprovedByName = record.ApprovedBy?.FullName,
            ApprovedAt = record.ApprovedAt,
            Notes = record.Notes,
            CreatedAt = record.CreatedAt
        };
    }
}
