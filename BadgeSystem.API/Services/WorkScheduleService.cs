using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class WorkScheduleService
{
    private readonly ApplicationDbContext _context;
    private static readonly string[] DayNames = { "", "Lunedì", "Martedì", "Mercoledì", "Giovedì", "Venerdì", "Sabato", "Domenica" };

    public WorkScheduleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<WorkScheduleDto>> GetAllSchedulesAsync()
    {
        var schedules = await _context.WorkSchedules
            .Include(ws => ws.User)
            .Include(ws => ws.Rules)
            .OrderByDescending(ws => ws.IsActive)
            .ThenBy(ws => ws.User.LastName)
            .ThenBy(ws => ws.User.FirstName)
            .ToListAsync();

        return schedules.Select(MapToDto).ToList();
    }

    public async Task<List<WorkScheduleDto>> GetSchedulesByUserAsync(int userId)
    {
        var schedules = await _context.WorkSchedules
            .Include(ws => ws.User)
            .Include(ws => ws.Rules)
            .Where(ws => ws.UserId == userId)
            .OrderByDescending(ws => ws.IsActive)
            .ThenByDescending(ws => ws.EffectiveFrom)
            .ToListAsync();

        return schedules.Select(MapToDto).ToList();
    }

    public async Task<WorkScheduleDto?> GetScheduleByIdAsync(int id)
    {
        var schedule = await _context.WorkSchedules
            .Include(ws => ws.User)
            .Include(ws => ws.Rules)
            .FirstOrDefaultAsync(ws => ws.Id == id);

        return schedule != null ? MapToDto(schedule) : null;
    }

    public async Task<WorkScheduleDto?> GetActiveScheduleForUserAsync(int userId, DateTime? forDate = null)
    {
        var date = forDate ?? DateTime.UtcNow.Date;

        var schedule = await _context.WorkSchedules
            .Include(ws => ws.User)
            .Include(ws => ws.Rules)
            .Where(ws => ws.UserId == userId && ws.IsActive)
            .Where(ws => ws.EffectiveFrom <= date && (ws.EffectiveTo == null || ws.EffectiveTo >= date))
            .FirstOrDefaultAsync();

        return schedule != null ? MapToDto(schedule) : null;
    }

    public async Task<WorkScheduleDto> CreateScheduleAsync(CreateWorkScheduleRequest request)
    {
        // Validate user exists
        var user = await _context.Users.FindAsync(request.UserId);
        if (user == null)
            throw new Exception("User not found");

        // Validate rules
        ValidateScheduleRules(request.Rules);

        var schedule = new WorkSchedule
        {
            UserId = request.UserId,
            Name = request.Name,
            IsActive = true,
            WeeklyHours = request.WeeklyHours,
            EffectiveFrom = request.EffectiveFrom,
            EffectiveTo = request.EffectiveTo
        };

        _context.WorkSchedules.Add(schedule);
        await _context.SaveChangesAsync();

        // Add rules
        foreach (var ruleRequest in request.Rules)
        {
            var rule = new WorkScheduleRule
            {
                WorkScheduleId = schedule.Id,
                DayOfWeek = ruleRequest.DayOfWeek,
                StartTime = ruleRequest.StartTime,
                EndTime = ruleRequest.EndTime,
                BreakStart = ruleRequest.BreakStart,
                BreakEnd = ruleRequest.BreakEnd,
                ExpectedHours = ruleRequest.ExpectedHours,
                IsWorkingDay = ruleRequest.IsWorkingDay
            };

            _context.WorkScheduleRules.Add(rule);
        }

        await _context.SaveChangesAsync();

        // Update user's current schedule
        user.CurrentWorkScheduleId = schedule.Id;
        await _context.SaveChangesAsync();

        return (await GetScheduleByIdAsync(schedule.Id))!;
    }

    public async Task<WorkScheduleDto> UpdateScheduleAsync(int id, UpdateWorkScheduleRequest request)
    {
        var schedule = await _context.WorkSchedules.FindAsync(id);
        if (schedule == null)
            throw new Exception("Schedule not found");

        if (!string.IsNullOrEmpty(request.Name))
            schedule.Name = request.Name;

        if (request.WeeklyHours.HasValue)
            schedule.WeeklyHours = request.WeeklyHours.Value;

        if (request.EffectiveTo.HasValue)
            schedule.EffectiveTo = request.EffectiveTo.Value;

        await _context.SaveChangesAsync();

        return (await GetScheduleByIdAsync(id))!;
    }

    public async Task<bool> DeleteScheduleAsync(int id)
    {
        var schedule = await _context.WorkSchedules
            .Include(ws => ws.Rules)
            .FirstOrDefaultAsync(ws => ws.Id == id);

        if (schedule == null)
            return false;

        _context.WorkSchedules.Remove(schedule);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> ActivateScheduleAsync(int id)
    {
        var schedule = await _context.WorkSchedules.FindAsync(id);
        if (schedule == null)
            return false;

        // Deactivate all other schedules for this user
        var otherSchedules = await _context.WorkSchedules
            .Where(ws => ws.UserId == schedule.UserId && ws.Id != id && ws.IsActive)
            .ToListAsync();

        foreach (var other in otherSchedules)
        {
            other.IsActive = false;
        }

        schedule.IsActive = true;

        // Update user's current schedule
        var user = await _context.Users.FindAsync(schedule.UserId);
        if (user != null)
        {
            user.CurrentWorkScheduleId = id;
        }

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<WorkScheduleRuleDto>> GetScheduleRulesAsync(int scheduleId)
    {
        var rules = await _context.WorkScheduleRules
            .Where(r => r.WorkScheduleId == scheduleId)
            .OrderBy(r => r.DayOfWeek)
            .ToListAsync();

        return rules.Select(MapRuleToDto).ToList();
    }

    public async Task<WorkScheduleRuleDto> AddRuleAsync(int scheduleId, CreateWorkScheduleRuleRequest request)
    {
        var schedule = await _context.WorkSchedules.FindAsync(scheduleId);
        if (schedule == null)
            throw new Exception("Schedule not found");

        // Check if rule already exists for this day
        var existingRule = await _context.WorkScheduleRules
            .FirstOrDefaultAsync(r => r.WorkScheduleId == scheduleId && r.DayOfWeek == request.DayOfWeek);

        if (existingRule != null)
            throw new Exception($"Rule already exists for {DayNames[request.DayOfWeek]}");

        var rule = new WorkScheduleRule
        {
            WorkScheduleId = scheduleId,
            DayOfWeek = request.DayOfWeek,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            BreakStart = request.BreakStart,
            BreakEnd = request.BreakEnd,
            ExpectedHours = request.ExpectedHours,
            IsWorkingDay = request.IsWorkingDay
        };

        _context.WorkScheduleRules.Add(rule);
        await _context.SaveChangesAsync();

        return MapRuleToDto(rule);
    }

    public async Task<WorkScheduleRuleDto> UpdateRuleAsync(int ruleId, CreateWorkScheduleRuleRequest request)
    {
        var rule = await _context.WorkScheduleRules.FindAsync(ruleId);
        if (rule == null)
            throw new Exception("Rule not found");

        rule.StartTime = request.StartTime;
        rule.EndTime = request.EndTime;
        rule.BreakStart = request.BreakStart;
        rule.BreakEnd = request.BreakEnd;
        rule.ExpectedHours = request.ExpectedHours;
        rule.IsWorkingDay = request.IsWorkingDay;

        await _context.SaveChangesAsync();

        return MapRuleToDto(rule);
    }

    public async Task<bool> DeleteRuleAsync(int ruleId)
    {
        var rule = await _context.WorkScheduleRules.FindAsync(ruleId);
        if (rule == null)
            return false;

        _context.WorkScheduleRules.Remove(rule);
        await _context.SaveChangesAsync();

        return true;
    }

    public decimal CalculateExpectedHours(WorkScheduleRule rule)
    {
        var workMinutes = (rule.EndTime - rule.StartTime).TotalMinutes;

        if (rule.BreakStart != null && rule.BreakEnd != null)
        {
            var breakMinutes = (rule.BreakEnd.Value - rule.BreakStart.Value).TotalMinutes;
            workMinutes -= breakMinutes;
        }

        return (decimal)(workMinutes / 60);
    }

    private void ValidateScheduleRules(List<CreateWorkScheduleRuleRequest> rules)
    {
        foreach (var rule in rules)
        {
            if (rule.DayOfWeek < 1 || rule.DayOfWeek > 7)
                throw new Exception("DayOfWeek must be between 1 (Monday) and 7 (Sunday)");

            if (rule.IsWorkingDay && rule.EndTime <= rule.StartTime)
                throw new Exception($"End time must be after start time for {DayNames[rule.DayOfWeek]}");

            if (rule.BreakStart.HasValue && rule.BreakEnd.HasValue)
            {
                if (rule.BreakEnd <= rule.BreakStart)
                    throw new Exception($"Break end must be after break start for {DayNames[rule.DayOfWeek]}");

                if (rule.BreakStart < rule.StartTime || rule.BreakEnd > rule.EndTime)
                    throw new Exception($"Break must be within work hours for {DayNames[rule.DayOfWeek]}");
            }

            if (rule.ExpectedHours < 0 || rule.ExpectedHours > 24)
                throw new Exception($"Expected hours must be between 0 and 24 for {DayNames[rule.DayOfWeek]}");
        }

        // Check for duplicate days
        var duplicateDays = rules.GroupBy(r => r.DayOfWeek).Where(g => g.Count() > 1).Select(g => g.Key);
        if (duplicateDays.Any())
        {
            var dayNames = string.Join(", ", duplicateDays.Select(d => DayNames[d]));
            throw new Exception($"Duplicate rules for: {dayNames}");
        }
    }

    private WorkScheduleDto MapToDto(WorkSchedule schedule)
    {
        return new WorkScheduleDto
        {
            Id = schedule.Id,
            UserId = schedule.UserId,
            UserFullName = schedule.User.FullName,
            Name = schedule.Name,
            IsActive = schedule.IsActive,
            WeeklyHours = schedule.WeeklyHours,
            EffectiveFrom = schedule.EffectiveFrom,
            EffectiveTo = schedule.EffectiveTo,
            Rules = schedule.Rules.Select(MapRuleToDto).OrderBy(r => r.DayOfWeek).ToList()
        };
    }

    private WorkScheduleRuleDto MapRuleToDto(WorkScheduleRule rule)
    {
        return new WorkScheduleRuleDto
        {
            Id = rule.Id,
            WorkScheduleId = rule.WorkScheduleId,
            DayOfWeek = rule.DayOfWeek,
            DayName = DayNames[rule.DayOfWeek],
            StartTime = rule.StartTime,
            EndTime = rule.EndTime,
            BreakStart = rule.BreakStart,
            BreakEnd = rule.BreakEnd,
            ExpectedHours = rule.ExpectedHours,
            IsWorkingDay = rule.IsWorkingDay
        };
    }
}
