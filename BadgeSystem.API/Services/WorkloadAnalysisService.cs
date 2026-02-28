using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class WorkloadAnalysisService
{
    private readonly ApplicationDbContext _context;

    // Thresholds for alerts
    private const int OVERTIME_WEEKLY_WARNING_HOURS = 10;
    private const int OVERTIME_WEEKLY_CRITICAL_HOURS = 15;
    private const int CONSECUTIVE_DAYS_WARNING = 6;
    private const int CONSECUTIVE_DAYS_CRITICAL = 10;
    private const int WEEKEND_WORK_WARNING = 2; // consecutive weekends
    private const int UNDERTIME_THRESHOLD_PERCENT = 80; // 80% of expected hours

    public WorkloadAnalysisService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<WorkloadAlertDto>> GetAllAlertsAsync(bool includeAcknowledged = false)
    {
        var query = _context.WorkloadAlerts
            .Include(wa => wa.User)
            .ThenInclude(u => u.Department)
            .Include(wa => wa.AcknowledgedBy)
            .AsQueryable();

        if (!includeAcknowledged)
            query = query.Where(wa => !wa.IsAcknowledged);

        var alerts = await query
            .OrderByDescending(wa => wa.Severity == "critical" ? 3 : wa.Severity == "warning" ? 2 : 1)
            .ThenByDescending(wa => wa.CreatedAt)
            .ToListAsync();

        return alerts.Select(MapToDto).ToList();
    }

    public async Task<List<WorkloadAlertDto>> GetUserAlertsAsync(int userId, bool includeAcknowledged = false)
    {
        var query = _context.WorkloadAlerts
            .Include(wa => wa.User)
            .ThenInclude(u => u.Department)
            .Include(wa => wa.AcknowledgedBy)
            .Where(wa => wa.UserId == userId);

        if (!includeAcknowledged)
            query = query.Where(wa => !wa.IsAcknowledged);

        var alerts = await query
            .OrderByDescending(wa => wa.CreatedAt)
            .ToListAsync();

        return alerts.Select(MapToDto).ToList();
    }

    public async Task<List<WorkloadAlertDto>> AcknowledgeAlertsAsync(List<int> alertIds, int acknowledgedById)
    {
        var alerts = await _context.WorkloadAlerts
            .Where(wa => alertIds.Contains(wa.Id))
            .ToListAsync();

        foreach (var alert in alerts)
        {
            alert.IsAcknowledged = true;
            alert.AcknowledgedById = acknowledgedById;
            alert.AcknowledgedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        // Reload with includes
        var updated = await _context.WorkloadAlerts
            .Include(wa => wa.User)
            .ThenInclude(u => u.Department)
            .Include(wa => wa.AcknowledgedBy)
            .Where(wa => alertIds.Contains(wa.Id))
            .ToListAsync();

        return updated.Select(MapToDto).ToList();
    }

    public async Task AnalyzeWorkloadAsync(List<int>? userIds, int? departmentId, DateTime periodStart, DateTime periodEnd)
    {
        var users = _context.Users.AsQueryable();

        if (userIds != null && userIds.Any())
            users = users.Where(u => userIds.Contains(u.Id));

        if (departmentId.HasValue)
            users = users.Where(u => u.DepartmentId == departmentId.Value);

        var userList = await users.Where(u => u.IsActive).ToListAsync();

        foreach (var user in userList)
        {
            await AnalyzeUserWorkloadAsync(user.Id, periodStart, periodEnd);
        }
    }

    public async Task AnalyzeUserWorkloadAsync(int userId, DateTime periodStart, DateTime periodEnd)
    {
        // 1. Check for excessive overtime
        await CheckOvertimeAlertAsync(userId, periodStart, periodEnd);

        // 2. Check for consecutive working days
        await CheckConsecutiveDaysAlertAsync(userId, periodStart, periodEnd);

        // 3. Check for weekend work
        await CheckWeekendWorkAlertAsync(userId, periodStart, periodEnd);

        // 4. Check for chronic undertime
        await CheckUndertimeAlertAsync(userId, periodStart, periodEnd);
    }

    private async Task CheckOvertimeAlertAsync(int userId, DateTime periodStart, DateTime periodEnd)
    {
        // Calculate weekly overtime
        var weekStart = periodStart.Date;
        while (weekStart.DayOfWeek != DayOfWeek.Monday)
            weekStart = weekStart.AddDays(-1);

        var weekEnd = weekStart.AddDays(6);
        if (weekEnd > periodEnd.Date)
            weekEnd = periodEnd.Date;

        var overtimeRecords = await _context.OvertimeRecords
            .Where(or => or.UserId == userId && or.Date >= weekStart && or.Date <= weekEnd)
            .ToListAsync();

        var totalOvertimeMinutes = overtimeRecords.Sum(or => or.OvertimeMinutes);
        if (totalOvertimeMinutes <= 0)
            return; // No overtime

        var overtimeHours = (decimal)totalOvertimeMinutes / 60;

        string severity;
        string description;

        if (overtimeHours >= OVERTIME_WEEKLY_CRITICAL_HOURS)
        {
            severity = "critical";
            description = $"Straordinario critico: {overtimeHours:F1} ore nella settimana dal {weekStart:dd/MM/yyyy} al {weekEnd:dd/MM/yyyy}";
        }
        else if (overtimeHours >= OVERTIME_WEEKLY_WARNING_HOURS)
        {
            severity = "warning";
            description = $"Straordinario elevato: {overtimeHours:F1} ore nella settimana dal {weekStart:dd/MM/yyyy} al {weekEnd:dd/MM/yyyy}";
        }
        else
        {
            return; // Below threshold
        }

        await CreateOrUpdateAlertAsync(
            userId,
            "overtime",
            severity,
            description,
            weekStart,
            weekEnd,
            overtimeHours,
            severity == "critical" ? OVERTIME_WEEKLY_CRITICAL_HOURS : OVERTIME_WEEKLY_WARNING_HOURS
        );
    }

    private async Task CheckConsecutiveDaysAlertAsync(int userId, DateTime periodStart, DateTime periodEnd)
    {
        var sessions = await _context.WorkSessions
            .Where(ws => ws.UserId == userId && ws.Date >= periodStart.Date && ws.Date <= periodEnd.Date)
            .OrderBy(ws => ws.Date)
            .ToListAsync();

        int consecutiveDays = 0;
        int maxConsecutiveDays = 0;
        DateTime? streakStart = null;
        DateTime? maxStreakStart = null;
        DateTime? maxStreakEnd = null;

        DateTime? previousDate = null;

        foreach (var session in sessions)
        {
            if (previousDate == null || (session.Date - previousDate.Value).Days == 1)
            {
                if (consecutiveDays == 0)
                    streakStart = session.Date;

                consecutiveDays++;

                if (consecutiveDays > maxConsecutiveDays)
                {
                    maxConsecutiveDays = consecutiveDays;
                    maxStreakStart = streakStart;
                    maxStreakEnd = session.Date;
                }
            }
            else
            {
                consecutiveDays = 1;
                streakStart = session.Date;
            }

            previousDate = session.Date;
        }

        if (maxConsecutiveDays < CONSECUTIVE_DAYS_WARNING)
            return;

        string severity = maxConsecutiveDays >= CONSECUTIVE_DAYS_CRITICAL ? "critical" : "warning";
        string description = $"Lavoro consecutivo: {maxConsecutiveDays} giorni senza riposo dal {maxStreakStart:dd/MM/yyyy} al {maxStreakEnd:dd/MM/yyyy}";

        await CreateOrUpdateAlertAsync(
            userId,
            "consecutive_days",
            severity,
            description,
            maxStreakStart!.Value,
            maxStreakEnd!.Value,
            maxConsecutiveDays,
            severity == "critical" ? CONSECUTIVE_DAYS_CRITICAL : CONSECUTIVE_DAYS_WARNING
        );
    }

    private async Task CheckWeekendWorkAlertAsync(int userId, DateTime periodStart, DateTime periodEnd)
    {
        var weekendSessions = await _context.WorkSessions
            .Where(ws => ws.UserId == userId &&
                         ws.Date >= periodStart.Date &&
                         ws.Date <= periodEnd.Date &&
                         (ws.Date.DayOfWeek == DayOfWeek.Saturday || ws.Date.DayOfWeek == DayOfWeek.Sunday))
            .OrderBy(ws => ws.Date)
            .ToListAsync();

        if (weekendSessions.Count == 0)
            return;

        // Group by weekend (Sat-Sun pairs)
        var weekends = new List<(DateTime start, DateTime end)>();
        DateTime? currentWeekendStart = null;

        foreach (var session in weekendSessions)
        {
            if (session.Date.DayOfWeek == DayOfWeek.Saturday)
            {
                currentWeekendStart = session.Date;
            }
            else if (session.Date.DayOfWeek == DayOfWeek.Sunday && currentWeekendStart.HasValue)
            {
                weekends.Add((currentWeekendStart.Value, session.Date));
                currentWeekendStart = null;
            }
        }

        // Count consecutive weekends
        int consecutiveWeekends = 0;
        int maxConsecutiveWeekends = 0;

        for (int i = 0; i < weekends.Count; i++)
        {
            if (i == 0 || (weekends[i].start - weekends[i - 1].end).Days <= 6)
            {
                consecutiveWeekends++;
                maxConsecutiveWeekends = Math.Max(maxConsecutiveWeekends, consecutiveWeekends);
            }
            else
            {
                consecutiveWeekends = 1;
            }
        }

        if (maxConsecutiveWeekends < WEEKEND_WORK_WARNING)
            return;

        string description = $"Lavoro weekend: {maxConsecutiveWeekends} weekend consecutivi lavorati";

        await CreateOrUpdateAlertAsync(
            userId,
            "weekend_work",
            "warning",
            description,
            periodStart,
            periodEnd,
            maxConsecutiveWeekends,
            WEEKEND_WORK_WARNING
        );
    }

    private async Task CheckUndertimeAlertAsync(int userId, DateTime periodStart, DateTime periodEnd)
    {
        var overtimeRecords = await _context.OvertimeRecords
            .Where(or => or.UserId == userId && or.Date >= periodStart.Date && or.Date <= periodEnd.Date)
            .ToListAsync();

        var totalExpectedMinutes = overtimeRecords.Sum(or => or.ExpectedMinutes);
        var totalActualMinutes = overtimeRecords.Sum(or => or.ActualMinutes);

        if (totalExpectedMinutes == 0)
            return;

        var percentage = (decimal)totalActualMinutes / totalExpectedMinutes * 100;

        if (percentage >= UNDERTIME_THRESHOLD_PERCENT)
            return; // Above threshold

        string description = $"Sotto-orario cronico: {percentage:F0}% delle ore previste lavorate nel periodo";

        await CreateOrUpdateAlertAsync(
            userId,
            "undertime",
            "info",
            description,
            periodStart,
            periodEnd,
            percentage,
            UNDERTIME_THRESHOLD_PERCENT
        );
    }

    private async Task CreateOrUpdateAlertAsync(
        int userId,
        string alertType,
        string severity,
        string description,
        DateTime periodStart,
        DateTime periodEnd,
        decimal metricValue,
        decimal thresholdValue)
    {
        // Check if similar alert already exists and is not acknowledged
        var existingAlert = await _context.WorkloadAlerts
            .FirstOrDefaultAsync(wa =>
                wa.UserId == userId &&
                wa.AlertType == alertType &&
                wa.PeriodStart == periodStart.Date &&
                wa.PeriodEnd == periodEnd.Date &&
                !wa.IsAcknowledged);

        if (existingAlert != null)
        {
            // Update existing alert
            existingAlert.Severity = severity;
            existingAlert.Description = description;
            existingAlert.MetricValue = metricValue;
            existingAlert.ThresholdValue = thresholdValue;
        }
        else
        {
            // Create new alert
            var alert = new WorkloadAlert
            {
                UserId = userId,
                AlertType = alertType,
                Severity = severity,
                Description = description,
                PeriodStart = periodStart.Date,
                PeriodEnd = periodEnd.Date,
                MetricValue = metricValue,
                ThresholdValue = thresholdValue,
                IsAcknowledged = false
            };

            _context.WorkloadAlerts.Add(alert);
        }

        await _context.SaveChangesAsync();
    }

    public async Task<WorkloadDashboardDto> GetWorkloadDashboardAsync(int? departmentId = null)
    {
        var alertsQuery = _context.WorkloadAlerts
            .Include(wa => wa.User)
            .ThenInclude(u => u.Department)
            .AsQueryable();

        if (departmentId.HasValue)
            alertsQuery = alertsQuery.Where(wa => wa.User.DepartmentId == departmentId.Value);

        var allAlerts = await alertsQuery.ToListAsync();

        var dashboard = new WorkloadDashboardDto
        {
            TotalAlerts = allAlerts.Count,
            CriticalAlerts = allAlerts.Count(a => a.Severity == "critical"),
            WarningAlerts = allAlerts.Count(a => a.Severity == "warning"),
            UnacknowledgedAlerts = allAlerts.Count(a => !a.IsAcknowledged),
            EmployeesInOverload = allAlerts.Select(a => a.UserId).Distinct().Count(),
            RecentAlerts = allAlerts
                .Where(a => !a.IsAcknowledged)
                .OrderByDescending(a => a.Severity == "critical" ? 3 : a.Severity == "warning" ? 2 : 1)
                .ThenByDescending(a => a.CreatedAt)
                .Take(10)
                .Select(MapToDto)
                .ToList()
        };

        // Department workloads
        if (!departmentId.HasValue)
        {
            var departments = await _context.Departments.ToListAsync();

            foreach (var dept in departments)
            {
                var deptAlerts = allAlerts.Where(a => a.User.DepartmentId == dept.Id).ToList();
                var employeeCount = await _context.Users.CountAsync(u => u.DepartmentId == dept.Id && u.IsActive);

                // Calculate average overtime for department
                var weekAgo = DateTime.UtcNow.Date.AddDays(-7);
                var overtimeRecords = await _context.OvertimeRecords
                    .Where(or => or.User.DepartmentId == dept.Id && or.Date >= weekAgo)
                    .ToListAsync();

                var avgOvertimeHours = employeeCount > 0
                    ? (decimal)overtimeRecords.Sum(or => or.OvertimeMinutes) / 60 / employeeCount
                    : 0;

                dashboard.DepartmentWorkloads.Add(new DepartmentWorkloadDto
                {
                    DepartmentId = dept.Id,
                    DepartmentName = dept.Name,
                    EmployeeCount = employeeCount,
                    AlertCount = deptAlerts.Count,
                    CriticalAlertCount = deptAlerts.Count(a => a.Severity == "critical"),
                    AverageOvertimeHours = Math.Round(avgOvertimeHours, 2)
                });
            }
        }

        return dashboard;
    }

    public async Task<MonthlyWorkloadAnalysisDto> GetMonthlyWorkloadAnalysisAsync(int year, int month, int? departmentId = null)
    {
        var startDate = new DateTime(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        var usersQuery = _context.Users
            .Include(u => u.Department)
            .Where(u => u.IsActive);

        if (departmentId.HasValue)
            usersQuery = usersQuery.Where(u => u.DepartmentId == departmentId.Value);

        var users = await usersQuery.ToListAsync();
        var employeeWorkloads = new List<EmployeeWorkloadDto>();

        foreach (var user in users)
        {
            // Get overtime records for the month
            var overtimeRecords = await _context.OvertimeRecords
                .Where(or => or.UserId == user.Id && or.Date >= startDate && or.Date <= endDate)
                .ToListAsync();

            // Calculate metrics
            var expectedMinutes = overtimeRecords.Sum(or => or.ExpectedMinutes);
            var actualMinutes = overtimeRecords.Sum(or => or.ActualMinutes);
            var overtimeMinutes = overtimeRecords.Sum(or => or.OvertimeMinutes);

            var expectedHours = (decimal)expectedMinutes / 60;
            var actualHours = (decimal)actualMinutes / 60;
            var overtimeHours = (decimal)overtimeMinutes / 60;
            var totalHours = actualHours + overtimeHours;

            var workloadPercentage = expectedHours > 0 ? (actualHours / expectedHours) * 100 : 0;

            // Determine workload status
            string workloadStatus;
            if (workloadPercentage >= 110)
                workloadStatus = "overworked";
            else if (workloadPercentage >= 90 && workloadPercentage < 110)
                workloadStatus = "balanced";
            else
                workloadStatus = "underworked";

            employeeWorkloads.Add(new EmployeeWorkloadDto
            {
                EmployeeId = user.Id,
                EmployeeName = user.FullName,
                Department = user.Department?.Name,
                ExpectedHours = expectedHours,
                ActualHours = actualHours,
                OvertimeHours = overtimeHours,
                TotalHours = totalHours,
                WorkloadPercentage = workloadPercentage,
                WorkloadStatus = workloadStatus
            });
        }

        return new MonthlyWorkloadAnalysisDto
        {
            EmployeeWorkloads = employeeWorkloads
        };
    }

    private WorkloadAlertDto MapToDto(WorkloadAlert alert)
    {
        return new WorkloadAlertDto
        {
            Id = alert.Id,
            UserId = alert.UserId,
            UserFullName = alert.User.FullName,
            DepartmentName = alert.User.Department?.Name,
            AlertType = alert.AlertType,
            Severity = alert.Severity,
            Description = alert.Description,
            PeriodStart = alert.PeriodStart,
            PeriodEnd = alert.PeriodEnd,
            MetricValue = alert.MetricValue,
            ThresholdValue = alert.ThresholdValue,
            IsAcknowledged = alert.IsAcknowledged,
            AcknowledgedById = alert.AcknowledgedById,
            AcknowledgedByName = alert.AcknowledgedBy?.FullName,
            AcknowledgedAt = alert.AcknowledgedAt,
            CreatedAt = alert.CreatedAt
        };
    }
}
