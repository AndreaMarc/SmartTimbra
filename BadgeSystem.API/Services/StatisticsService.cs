using BadgeSystem.API.Data;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class StatisticsService
{
    private readonly ApplicationDbContext _context;

    public StatisticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var today = DateTime.UtcNow.Date;

        var totalEmployees = await _context.Users.CountAsync(u => u.IsActive && u.Role == "Employee");

        var presentToday = await _context.WorkSessions
            .CountAsync(ws => ws.Date == today && ws.ExitTime == null);

        var totalEntriesToday = await _context.TimeEntries
            .CountAsync(te => te.Timestamp.Date == today);

        var departments = await _context.Departments.CountAsync();

        return new DashboardStats
        {
            TotalEmployees = totalEmployees,
            PresentToday = presentToday,
            AbsentToday = totalEmployees - presentToday,
            TotalEntriesToday = totalEntriesToday,
            TotalDepartments = departments
        };
    }

    public async Task<DepartmentStats> GetDepartmentStatsAsync(int departmentId)
    {
        var today = DateTime.UtcNow.Date;

        var totalEmployees = await _context.Users
            .CountAsync(u => u.DepartmentId == departmentId && u.IsActive && u.Role == "Employee");

        var presentToday = await _context.WorkSessions
            .Where(ws => ws.Date == today && ws.ExitTime == null && ws.User.DepartmentId == departmentId)
            .CountAsync();

        var department = await _context.Departments
            .Include(d => d.Manager)
            .FirstOrDefaultAsync(d => d.Id == departmentId);

        return new DepartmentStats
        {
            DepartmentId = departmentId,
            DepartmentName = department?.Name ?? "",
            ManagerName = department?.Manager?.FullName,
            TotalEmployees = totalEmployees,
            PresentToday = presentToday,
            AbsentToday = totalEmployees - presentToday
        };
    }

    public async Task<List<UserPresenceStatus>> GetPresentEmployeesAsync(int? departmentId = null)
    {
        var today = DateTime.UtcNow.Date;

        var query = _context.WorkSessions
            .Include(ws => ws.User)
            .ThenInclude(u => u.Department)
            .Where(ws => ws.Date == today && ws.ExitTime == null);

        if (departmentId.HasValue)
            query = query.Where(ws => ws.User.DepartmentId == departmentId);

        var sessions = await query.ToListAsync();

        return sessions.Select(ws => new UserPresenceStatus
        {
            UserId = ws.UserId,
            UserFullName = ws.User.FullName,
            DepartmentName = ws.User.Department?.Name,
            EntryTime = ws.EntryTime,
            IsPresent = true
        }).ToList();
    }

    public async Task<List<UserPresenceStatus>> GetAbsentEmployeesAsync(int? departmentId = null)
    {
        var today = DateTime.UtcNow.Date;

        var presentUserIds = await _context.WorkSessions
            .Where(ws => ws.Date == today && ws.ExitTime == null)
            .Select(ws => ws.UserId)
            .ToListAsync();

        var query = _context.Users
            .Include(u => u.Department)
            .Where(u => u.IsActive && u.Role == "Employee" && !presentUserIds.Contains(u.Id));

        if (departmentId.HasValue)
            query = query.Where(u => u.DepartmentId == departmentId);

        var users = await query.ToListAsync();

        return users.Select(u => new UserPresenceStatus
        {
            UserId = u.Id,
            UserFullName = u.FullName,
            DepartmentName = u.Department?.Name,
            EntryTime = null,
            IsPresent = false
        }).ToList();
    }

    public async Task<LiveDashboardData> GetLiveDashboardAsync(int? departmentId = null, int? siteId = null)
    {
        var today = DateTime.UtcNow.Date;
        var now = DateTime.UtcNow;
        var currentDayOfWeek = now.DayOfWeek;

        // Get all active employees with filters
        var usersQuery = _context.Users
            .Include(u => u.Department)
            .Include(u => u.UserSites)
            .ThenInclude(us => us.Site)
            .Include(u => u.WorkSchedules.Where(ws => ws.IsActive && ws.EffectiveFrom <= today && (!ws.EffectiveTo.HasValue || ws.EffectiveTo >= today)))
            .ThenInclude(ws => ws.Rules)
            .Where(u => u.IsActive && u.Role == "Employee");

        if (departmentId.HasValue)
            usersQuery = usersQuery.Where(u => u.DepartmentId == departmentId);

        if (siteId.HasValue)
            usersQuery = usersQuery.Where(u => u.UserSites.Any(us => us.SiteId == siteId));

        var users = await usersQuery.ToListAsync();

        // Get today's open work sessions (present employees)
        var presentUserIds = await _context.WorkSessions
            .Where(ws => ws.Date == today && ws.ExitTime == null)
            .Select(ws => ws.UserId)
            .ToHashSetAsync();

        // Get entry times for present employees
        var entryTimes = await _context.WorkSessions
            .Where(ws => ws.Date == today && ws.ExitTime == null)
            .ToDictionaryAsync(ws => ws.UserId, ws => ws.EntryTime);

        // Map users to DTO with presence status and schedule info
        var presentEmployees = users
            .Where(u => presentUserIds.Contains(u.Id))
            .Select(u => MapUserToDtoWithSchedule(u, true, entryTimes.GetValueOrDefault(u.Id), currentDayOfWeek))
            .ToList();

        var absentEmployees = users
            .Where(u => !presentUserIds.Contains(u.Id))
            .Select(u => MapUserToDtoWithSchedule(u, false, null, currentDayOfWeek))
            .ToList();

        // Calculate expected vs actual counts
        var expectedPresentCount = presentEmployees.Count(e => e.IsExpectedPresent) + absentEmployees.Count(e => e.IsExpectedPresent);
        var offDutyCount = absentEmployees.Count(e => !e.IsExpectedPresent);

        return new LiveDashboardData
        {
            TotalEmployees = users.Count,
            PresentCount = presentEmployees.Count,
            AbsentCount = absentEmployees.Count(e => e.IsExpectedPresent), // Only count expected absences
            OffDutyCount = offDutyCount,
            ExpectedPresentCount = expectedPresentCount,
            PresentEmployees = presentEmployees,
            AbsentEmployees = absentEmployees,
            LastUpdate = DateTime.UtcNow
        };
    }

    private EmployeePresenceDto MapUserToDto(Models.Entities.User user, bool isPresent, DateTime? entryTime)
    {
        var primarySite = user.UserSites?.FirstOrDefault(us => us.IsPrimary)?.Site;

        return new EmployeePresenceDto
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name,
            PrimarySiteId = primarySite?.Id,
            PrimarySiteName = primarySite?.Name,
            IsPresent = isPresent,
            EntryTime = entryTime
        };
    }

    private EmployeePresenceDto MapUserToDtoWithSchedule(Models.Entities.User user, bool isPresent, DateTime? entryTime, DayOfWeek currentDayOfWeek)
    {
        var primarySite = user.UserSites?.FirstOrDefault(us => us.IsPrimary)?.Site;

        // Get active schedule
        var activeSchedule = user.WorkSchedules?.FirstOrDefault();
        // Convert DayOfWeek enum to int (Monday=1, Sunday=7)
        int dayOfWeekInt = currentDayOfWeek == DayOfWeek.Sunday ? 7 : (int)currentDayOfWeek;
        var scheduleRule = activeSchedule?.Rules?.FirstOrDefault(r => r.DayOfWeek == dayOfWeekInt);

        bool isExpectedPresent = scheduleRule != null;
        TimeSpan? expectedStart = scheduleRule?.StartTime;
        TimeSpan? expectedEnd = scheduleRule?.EndTime;

        return new EmployeePresenceDto
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name,
            PrimarySiteId = primarySite?.Id,
            PrimarySiteName = primarySite?.Name,
            IsPresent = isPresent,
            EntryTime = entryTime,
            IsExpectedPresent = isExpectedPresent,
            ExpectedStartTime = expectedStart,
            ExpectedEndTime = expectedEnd,
            Email = user.Email,
            PhoneNumber = null // PhoneNumber field doesn't exist in User entity yet
        };
    }

    public async Task<List<RecentActivityDto>> GetRecentActivityAsync(int limit, int? departmentId)
    {
        var query = _context.TimeEntries
            .Include(te => te.User)
                .ThenInclude(u => u.Department)
            .OrderByDescending(te => te.Timestamp)
            .AsQueryable();

        // Filter by department if specified
        if (departmentId.HasValue)
        {
            query = query.Where(te => te.User.DepartmentId == departmentId);
        }

        var entries = await query
            .Take(limit)
            .ToListAsync();

        return entries.Select(te => new RecentActivityDto
        {
            TimeEntryId = te.Id,
            UserId = te.UserId,
            UserName = te.User.FullName,
            DepartmentName = te.User.Department?.Name,
            Type = te.EntryType, // "Entry" or "Exit"
            Timestamp = te.Timestamp,
            BadgeType = te.BadgeType
        }).ToList();
    }

    public async Task<AlertsData> GetAlertsAsync(int? departmentId)
    {
        var today = DateTime.UtcNow.Date;
        var standardStartTime = new TimeSpan(9, 0, 0); // 9:00 AM
        var standardEndTime = new TimeSpan(17, 0, 0); // 5:00 PM

        var alerts = new AlertsData
        {
            LateArrivals = new List<AlertDto>(),
            EarlyExits = new List<AlertDto>(),
            UnexpectedAbsences = new List<AlertDto>()
        };

        // Get all active employees
        var usersQuery = _context.Users
            .Include(u => u.Department)
            .Where(u => u.IsActive && u.Role == "Employee");

        if (departmentId.HasValue)
            usersQuery = usersQuery.Where(u => u.DepartmentId == departmentId);

        var users = await usersQuery.ToListAsync();

        // Get today's work sessions
        var todaySessions = await _context.WorkSessions
            .Include(ws => ws.User)
                .ThenInclude(u => u.Department)
            .Where(ws => ws.Date == today)
            .ToListAsync();

        var presentUserIds = todaySessions
            .Where(s => s.ExitTime == null)
            .Select(s => s.UserId)
            .ToHashSet();

        // Check for late arrivals
        foreach (var session in todaySessions.Where(s => s.ExitTime == null))
        {
            if (session.EntryTime.TimeOfDay > standardStartTime.Add(TimeSpan.FromMinutes(15)))
            {
                var minutesLate = (int)(session.EntryTime.TimeOfDay - standardStartTime).TotalMinutes;
                alerts.LateArrivals.Add(new AlertDto
                {
                    UserId = session.UserId,
                    UserName = session.User.FullName,
                    DepartmentName = session.User.Department?.Name,
                    Type = "LateArrival",
                    Severity = minutesLate > 30 ? "High" : "Medium",
                    Message = $"Entrata in ritardo di {minutesLate} minuti",
                    Timestamp = session.EntryTime
                });
            }
        }

        // Check for early exits (closed sessions with early exit time)
        var closedTodaySessions = todaySessions.Where(s => s.ExitTime != null);
        foreach (var session in closedTodaySessions)
        {
            if (session.ExitTime.HasValue && session.ExitTime.Value.TimeOfDay < standardEndTime.Subtract(TimeSpan.FromMinutes(15)))
            {
                var minutesEarly = (int)(standardEndTime - session.ExitTime.Value.TimeOfDay).TotalMinutes;
                alerts.EarlyExits.Add(new AlertDto
                {
                    UserId = session.UserId,
                    UserName = session.User.FullName,
                    DepartmentName = session.User.Department?.Name,
                    Type = "EarlyExit",
                    Severity = minutesEarly > 60 ? "High" : "Low",
                    Message = $"Uscita anticipata di {minutesEarly} minuti",
                    Timestamp = session.ExitTime.Value
                });
            }
        }

        // Check for unexpected absences (employees with high attendance rate)
        var absentUserIds = users
            .Where(u => !presentUserIds.Contains(u.Id))
            .Select(u => u.Id)
            .ToList();

        // Get attendance history for last 30 days for absent employees
        var thirtyDaysAgo = today.AddDays(-30);
        var attendanceHistory = await _context.WorkSessions
            .Where(ws => absentUserIds.Contains(ws.UserId) && ws.Date >= thirtyDaysAgo && ws.Date < today)
            .GroupBy(ws => ws.UserId)
            .Select(g => new
            {
                UserId = g.Key,
                DaysPresent = g.Select(ws => ws.Date).Distinct().Count()
            })
            .ToListAsync();

        foreach (var history in attendanceHistory.Where(h => h.DaysPresent >= 25)) // High attendance (>80%)
        {
            var user = users.FirstOrDefault(u => u.Id == history.UserId);
            if (user != null)
            {
                alerts.UnexpectedAbsences.Add(new AlertDto
                {
                    UserId = user.Id,
                    UserName = user.FullName,
                    DepartmentName = user.Department?.Name,
                    Type = "UnexpectedAbsence",
                    Severity = "Medium",
                    Message = $"Assente (presenza abituale: {history.DaysPresent}/30 giorni)",
                    Timestamp = DateTime.UtcNow
                });
            }
        }

        return alerts;
    }

    public async Task<OvertimeDashboardSummaryDto> GetOvertimeSummaryForDashboardAsync(int? departmentId = null)
    {
        var today = DateTime.UtcNow.Date;

        // Get pending overtime approvals
        var pendingQuery = _context.OvertimeRecords
            .Include(or => or.User)
            .ThenInclude(u => u.Department)
            .Where(or => !or.IsApproved && or.OvertimeMinutes > 0);

        if (departmentId.HasValue)
            pendingQuery = pendingQuery.Where(or => or.User.DepartmentId == departmentId.Value);

        var pendingRecords = await pendingQuery
            .OrderBy(or => or.Date)
            .Take(10) // Limit to 10 most recent
            .ToListAsync();

        // Get today's overtime totals
        var todayOvertimeQuery = _context.OvertimeRecords
            .Where(or => or.Date == today);

        if (departmentId.HasValue)
        {
            todayOvertimeQuery = todayOvertimeQuery
                .Where(or => or.User.DepartmentId == departmentId.Value);
        }

        var todayOvertime = await todayOvertimeQuery.ToListAsync();
        var todayTotalMinutes = todayOvertime.Sum(or => or.OvertimeMinutes);

        // Get this week's overtime totals
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek + 1); // Monday
        var weekOvertimeQuery = _context.OvertimeRecords
            .Where(or => or.Date >= startOfWeek && or.Date <= today);

        if (departmentId.HasValue)
        {
            weekOvertimeQuery = weekOvertimeQuery
                .Where(or => or.User.DepartmentId == departmentId.Value);
        }

        var weekOvertime = await weekOvertimeQuery.ToListAsync();
        var weekTotalMinutes = weekOvertime.Sum(or => or.OvertimeMinutes);

        return new OvertimeDashboardSummaryDto
        {
            PendingApprovalsCount = pendingRecords.Count,
            TodayOvertimeHours = Math.Round((decimal)todayTotalMinutes / 60, 2),
            WeekOvertimeHours = Math.Round((decimal)weekTotalMinutes / 60, 2),
            PendingApprovals = pendingRecords.Select(or => new OvertimeApprovalItemDto
            {
                Id = or.Id,
                UserId = or.UserId,
                UserName = or.User.FullName,
                DepartmentName = or.User.Department?.Name,
                Date = or.Date,
                OvertimeHours = Math.Round((decimal)or.OvertimeMinutes / 60, 2),
                OvertimeMinutes = or.OvertimeMinutes
            }).ToList()
        };
    }

    public async Task<bool> AcknowledgeAlertAsync(int alertId, int acknowledgedById)
    {
        var alert = await _context.WorkloadAlerts.FindAsync(alertId);
        if (alert == null)
            return false;

        alert.IsAcknowledged = true;
        alert.AcknowledgedById = acknowledgedById;
        alert.AcknowledgedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}

public class DashboardStats
{
    public int TotalEmployees { get; set; }
    public int PresentToday { get; set; }
    public int AbsentToday { get; set; }
    public int TotalEntriesToday { get; set; }
    public int TotalDepartments { get; set; }
}

public class DepartmentStats
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string? ManagerName { get; set; }
    public int TotalEmployees { get; set; }
    public int PresentToday { get; set; }
    public int AbsentToday { get; set; }
}

public class UserPresenceStatus
{
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public DateTime? EntryTime { get; set; }
    public bool IsPresent { get; set; }
}

public class LiveDashboardData
{
    public int TotalEmployees { get; set; }
    public int PresentCount { get; set; }
    public int AbsentCount { get; set; }
    public int OffDutyCount { get; set; }
    public int ExpectedPresentCount { get; set; }
    public List<EmployeePresenceDto> PresentEmployees { get; set; } = new();
    public List<EmployeePresenceDto> AbsentEmployees { get; set; } = new();
    public DateTime LastUpdate { get; set; }
}

public class EmployeePresenceDto
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public int? PrimarySiteId { get; set; }
    public string? PrimarySiteName { get; set; }
    public bool IsPresent { get; set; }
    public DateTime? EntryTime { get; set; }
    public bool IsExpectedPresent { get; set; }
    public TimeSpan? ExpectedStartTime { get; set; }
    public TimeSpan? ExpectedEndTime { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}

public class RecentActivityDto
{
    public int TimeEntryId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public string Type { get; set; } = string.Empty; // "Entry" or "Exit"
    public DateTime Timestamp { get; set; }
    public string BadgeType { get; set; } = string.Empty;
}

public class AlertsData
{
    public List<AlertDto> LateArrivals { get; set; } = new();
    public List<AlertDto> EarlyExits { get; set; } = new();
    public List<AlertDto> UnexpectedAbsences { get; set; } = new();
    public int TotalAlerts => LateArrivals.Count + EarlyExits.Count + UnexpectedAbsences.Count;
}

public class AlertDto
{
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public string Type { get; set; } = string.Empty; // "LateArrival", "EarlyExit", "UnexpectedAbsence"
    public string Severity { get; set; } = string.Empty; // "Low", "Medium", "High"
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}

public class OvertimeDashboardSummaryDto
{
    public int PendingApprovalsCount { get; set; }
    public decimal TodayOvertimeHours { get; set; }
    public decimal WeekOvertimeHours { get; set; }
    public List<OvertimeApprovalItemDto> PendingApprovals { get; set; } = new();
}

public class OvertimeApprovalItemDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public DateTime Date { get; set; }
    public decimal OvertimeHours { get; set; }
    public int OvertimeMinutes { get; set; }
}
