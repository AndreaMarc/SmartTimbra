using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

/// <summary>
/// Service for Advanced Reporting and Business Intelligence
/// Generates executive dashboards, KPIs, and various business reports
/// </summary>
public class ReportService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ReportService> _logger;

    public ReportService(ApplicationDbContext context, ILogger<ReportService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ============ Executive Dashboard ============

    public async Task<ExecutiveDashboardDto> GetExecutiveDashboardAsync()
    {
        var today = DateTime.Today;
        var firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

        var dashboard = new ExecutiveDashboardDto
        {
            GeneratedAt = DateTime.UtcNow,
            AttendanceKPIs = await GetAttendanceKPIsAsync(today, firstDayOfMonth),
            LeaveKPIs = await GetLeaveKPIsAsync(firstDayOfMonth),
            ProjectKPIs = await GetProjectKPIsAsync(firstDayOfMonth),
            CostKPIs = await GetCostKPIsAsync(firstDayOfMonth),
            DepartmentSummaries = await GetDepartmentSummariesAsync(today),
            AttendanceTrend = await GetAttendanceTrendAsync(today.AddDays(-30), today)
        };

        return dashboard;
    }

    private async Task<AttendanceKPIsDto> GetAttendanceKPIsAsync(DateTime today, DateTime monthStart)
    {
        var totalEmployees = await _context.Users
            .Where(u => u.IsActive && u.Role == "Employee")
            .CountAsync();

        var todayEntries = await _context.WorkSessions
            .Where(t => t.Date.Date == today)
            .ToListAsync();

        var presentToday = todayEntries.Select(t => t.UserId).Distinct().Count();

        var onLeaveToday = await _context.LeaveRequests
            .Where(l => l.Status == "Approved" &&
                       l.StartDate.Date <= today &&
                       l.EndDate.Date >= today)
            .Select(l => l.UserId)
            .Distinct()
            .CountAsync();

        var absentToday = totalEmployees - presentToday - onLeaveToday;

        var attendanceRate = totalEmployees > 0
            ? (decimal)presentToday / totalEmployees * 100
            : 0;

        var monthHours = await _context.WorkSessions
            .Where(t => t.Date >= monthStart && t.Duration.HasValue)
            .SumAsync(t => (decimal)(t.Duration!.Value / 60.0));

        var workingDays = GetWorkingDaysInMonth(monthStart);
        var avgHoursPerDay = workingDays > 0 ? monthHours / workingDays : 0;

        var overtimeHours = monthHours - (totalEmployees * workingDays * 8);

        return new AttendanceKPIsDto
        {
            TotalEmployees = totalEmployees,
            PresentToday = presentToday,
            AbsentToday = absentToday,
            OnLeaveToday = onLeaveToday,
            AttendanceRate = Math.Round(attendanceRate, 2),
            AverageHoursPerDay = Math.Round(avgHoursPerDay, 2),
            OvertimeHoursThisMonth = Math.Max(0, Math.Round(overtimeHours, 2))
        };
    }

    private async Task<LeaveKPIsDto> GetLeaveKPIsAsync(DateTime monthStart)
    {
        var currentYear = DateTime.Today.Year;

        var pendingRequests = await _context.LeaveRequests
            .Where(l => l.Status == "Pending")
            .CountAsync();

        var approvedThisMonth = await _context.LeaveRequests
            .Where(l => l.Status == "Approved" && l.UpdatedAt >= monthStart)
            .CountAsync();

        var balances = await _context.LeaveBalances
            .Where(b => b.Year == currentYear)
            .ToListAsync();

        var avgBalance = balances.Any()
            ? balances.Average(b => b.VacationDaysRemaining)
            : 0;

        var lowBalanceCount = balances.Count(b => b.VacationDaysRemaining < 5);

        var leaveTypeUsage = await _context.LeaveRequests
            .Where(l => l.Status == "Approved" && l.StartDate.Year == currentYear)
            .Include(l => l.LeaveType)
            .GroupBy(l => new { l.LeaveType.Name, l.LeaveType.Color })
            .Select(g => new LeaveTypeUsageDto
            {
                LeaveTypeName = g.Key.Name,
                RequestCount = g.Count(),
                TotalDays = g.Sum(l => l.TotalDays),
                Color = g.Key.Color
            })
            .ToListAsync();

        return new LeaveKPIsDto
        {
            PendingRequests = pendingRequests,
            ApprovedThisMonth = approvedThisMonth,
            AverageLeaveBalance = Math.Round(avgBalance, 2),
            EmployeesWithLowBalance = lowBalanceCount,
            LeaveTypeUsage = leaveTypeUsage
        };
    }

    private async Task<ProjectKPIsDto> GetProjectKPIsAsync(DateTime monthStart)
    {
        var activeProjects = await _context.Projects
            .Where(p => p.Status == "Active")
            .CountAsync();

        var completedThisMonth = await _context.Projects
            .Where(p => p.Status == "Completed" && p.EndDate >= monthStart)
            .CountAsync();

        var overBudgetProjects = await _context.Projects
            .Where(p => p.Status == "Active" &&
                       p.BudgetAmount.HasValue &&
                       p.ActualCost > p.BudgetAmount.Value)
            .CountAsync();

        var totalBudget = await _context.Projects
            .Where(p => p.Status == "Active" && p.BudgetAmount.HasValue)
            .SumAsync(p => p.BudgetAmount!.Value);

        var totalActualCost = await _context.Projects
            .Where(p => p.Status == "Active")
            .SumAsync(p => p.ActualCost);

        var budgetUtilization = totalBudget > 0
            ? (totalActualCost / totalBudget) * 100
            : 0;

        var totalHours = await _context.ProjectTimeEntries
            .Where(t => t.Status == "Approved" && t.Date >= monthStart)
            .SumAsync(t => t.Hours);

        return new ProjectKPIsDto
        {
            ActiveProjects = activeProjects,
            CompletedThisMonth = completedThisMonth,
            OverBudgetProjects = overBudgetProjects,
            TotalBudget = Math.Round(totalBudget, 2),
            TotalActualCost = Math.Round(totalActualCost, 2),
            BudgetUtilization = Math.Round(budgetUtilization, 2),
            TotalHoursLogged = Math.Round(totalHours, 2)
        };
    }

    private async Task<CostKPIsDto> GetCostKPIsAsync(DateTime monthStart)
    {
        // Simplified cost calculation
        var projectCost = await _context.ProjectTimeEntries
            .Where(t => t.Date >= monthStart && t.Cost.HasValue)
            .SumAsync(t => t.Cost!.Value);

        // Simplified: assume overtime if Duration > 480 minutes (8 hours)
        var overtimeCost = await _context.WorkSessions
            .Where(t => t.Date >= monthStart && t.Duration.HasValue && t.Duration > 480)
            .SumAsync(t => (decimal)((t.Duration!.Value - 480) / 60.0) * 25); // €25/hour overtime

        var employeeCount = await _context.Users
            .Where(u => u.IsActive && u.Role == "Employee")
            .CountAsync();

        var avgPayroll = employeeCount * 2500; // Avg €2500/employee
        var totalCost = avgPayroll + overtimeCost + projectCost;

        return new CostKPIsDto
        {
            TotalPayrollCost = avgPayroll,
            OvertimeCost = Math.Round(overtimeCost, 2),
            ProjectCost = Math.Round(projectCost, 2),
            TotalCostThisMonth = Math.Round(totalCost, 2),
            CostPerEmployee = employeeCount > 0 ? Math.Round(totalCost / employeeCount, 2) : 0
        };
    }

    private async Task<List<DepartmentSummaryDto>> GetDepartmentSummariesAsync(DateTime today)
    {
        var departments = await _context.Departments
            .Include(d => d.Employees)
            .ToListAsync();

        var summaries = new List<DepartmentSummaryDto>();

        foreach (var dept in departments)
        {
            var employeeCount = dept.Employees.Count(u => u.IsActive && u.Role == "Employee");

            var presentToday = await _context.WorkSessions
                .Where(t => t.Date.Date == today && dept.Employees.Select(u => u.Id).Contains(t.UserId))
                .Select(t => t.UserId)
                .Distinct()
                .CountAsync();

            var attendanceRate = employeeCount > 0
                ? (decimal)presentToday / employeeCount * 100
                : 0;

            var activeProjects = await _context.ProjectAssignments
                .Where(a => dept.Employees.Select(u => u.Id).Contains(a.UserId))
                .Select(a => a.ProjectId)
                .Distinct()
                .CountAsync();

            summaries.Add(new DepartmentSummaryDto
            {
                DepartmentId = dept.Id,
                DepartmentName = dept.Name,
                EmployeeCount = employeeCount,
                PresentToday = presentToday,
                AttendanceRate = Math.Round(attendanceRate, 2),
                AverageOvertimeHours = 0, // TODO: Calculate
                ActiveProjects = activeProjects,
                TotalCost = employeeCount * 2500 // Simplified
            });
        }

        return summaries;
    }

    private async Task<List<TrendDataDto>> GetAttendanceTrendAsync(DateTime startDate, DateTime endDate)
    {
        var trend = new List<TrendDataDto>();
        var currentDate = startDate;

        while (currentDate <= endDate)
        {
            var presentCount = await _context.WorkSessions
                .Where(t => t.Date.Date == currentDate)
                .Select(t => t.UserId)
                .Distinct()
                .CountAsync();

            trend.Add(new TrendDataDto
            {
                Date = currentDate,
                Value = presentCount,
                Label = currentDate.ToString("dd/MM")
            });

            currentDate = currentDate.AddDays(1);
        }

        return trend;
    }

    // ============ Attendance Reports ============

    public async Task<AttendanceReportDto> GetAttendanceReportAsync(ReportRequestDto request)
    {
        var employees = await _context.Users
            .Where(u => u.IsActive && u.Role == "Employee")
            .Where(u => !request.DepartmentId.HasValue || u.DepartmentId == request.DepartmentId)
            .Where(u => !request.UserId.HasValue || u.Id == request.UserId)
            .Include(u => u.Department)
            .ToListAsync();

        var rows = new List<AttendanceReportRowDto>();

        foreach (var emp in employees)
        {
            var entries = await _context.WorkSessions
                .Where(t => t.UserId == emp.Id &&
                           t.Date >= request.StartDate &&
                           t.Date <= request.EndDate)
                .ToListAsync();

            var presentDays = entries.Select(t => t.Date.Date).Distinct().Count();
            var totalDays = GetWorkingDays(request.StartDate, request.EndDate);

            var leaveRequests = await _context.LeaveRequests
                .Where(l => l.UserId == emp.Id &&
                           l.Status == "Approved" &&
                           l.StartDate <= request.EndDate &&
                           l.EndDate >= request.StartDate)
                .ToListAsync();

            var leaveDays = (int)leaveRequests.Sum(l => l.TotalDays);
            var absentDays = totalDays - presentDays - leaveDays;

            var totalHours = entries.Where(e => e.Duration.HasValue).Sum(e => (decimal)(e.Duration!.Value / 60.0));

            var standardHours = presentDays * 8;
            var overtimeHours = Math.Max(0, totalHours - standardHours);

            var attendanceRate = totalDays > 0
                ? (decimal)presentDays / totalDays * 100
                : 0;

            rows.Add(new AttendanceReportRowDto
            {
                UserId = emp.Id,
                EmployeeName = $"{emp.FirstName} {emp.LastName}",
                Department = emp.Department?.Name ?? "N/A",
                TotalDays = totalDays,
                PresentDays = presentDays,
                AbsentDays = absentDays,
                LeaveDays = leaveDays,
                AttendanceRate = Math.Round(attendanceRate, 2),
                TotalHours = Math.Round(totalHours, 2),
                OvertimeHours = Math.Round(overtimeHours, 2)
            });
        }

        var summary = new AttendanceReportSummaryDto
        {
            TotalEmployees = rows.Count,
            AverageAttendanceRate = rows.Any() ? Math.Round(rows.Average(r => r.AttendanceRate), 2) : 0,
            TotalHours = Math.Round(rows.Sum(r => r.TotalHours), 2),
            TotalOvertimeHours = Math.Round(rows.Sum(r => r.OvertimeHours), 2),
            TotalAbsences = rows.Sum(r => r.AbsentDays)
        };

        return new AttendanceReportDto
        {
            Rows = rows,
            Summary = summary
        };
    }

    // ============ Leave Reports ============

    public async Task<LeaveReportDto> GetLeaveReportAsync(ReportRequestDto request)
    {
        var leaveRequests = await _context.LeaveRequests
            .Where(l => l.StartDate >= request.StartDate && l.EndDate <= request.EndDate)
            .Where(l => !request.DepartmentId.HasValue || l.User.DepartmentId == request.DepartmentId)
            .Where(l => !request.UserId.HasValue || l.UserId == request.UserId)
            .Include(l => l.User)
            .ThenInclude(u => u.Department)
            .Include(l => l.LeaveType)
            .ToListAsync();

        var rows = leaveRequests.Select(l => new LeaveReportRowDto
        {
            UserId = l.UserId,
            EmployeeName = $"{l.User.FirstName} {l.User.LastName}",
            Department = l.User.Department?.Name ?? "N/A",
            LeaveType = l.LeaveType.Name,
            StartDate = l.StartDate,
            EndDate = l.EndDate,
            Days = l.TotalDays,
            Status = l.Status
        }).ToList();

        var summary = new LeaveReportSummaryDto
        {
            TotalRequests = rows.Count,
            TotalDays = Math.Round(rows.Sum(r => r.Days), 2),
            ByStatus = rows.GroupBy(r => r.Status)
                .ToDictionary(g => g.Key, g => g.Count()),
            ByLeaveType = rows.GroupBy(r => r.LeaveType)
                .ToDictionary(g => g.Key, g => g.Sum(r => r.Days))
        };

        return new LeaveReportDto
        {
            Rows = rows,
            Summary = summary
        };
    }

    // ============ Project Reports ============

    public async Task<ProjectReportDto> GetProjectReportAsync(ReportRequestDto request)
    {
        var projects = await _context.Projects
            .Where(p => !request.ProjectId.HasValue || p.Id == request.ProjectId)
            .ToListAsync();

        var rows = projects.Select(p => new ProjectReportRowDto
        {
            ProjectId = p.Id,
            ProjectCode = p.Code,
            ProjectName = p.Name,
            ClientName = p.ClientName ?? "N/A",
            Status = p.Status,
            BudgetHours = p.BudgetHours,
            ActualHours = p.ActualHours,
            HoursVariance = p.BudgetHours.HasValue ? p.ActualHours - p.BudgetHours.Value : 0,
            BudgetAmount = p.BudgetAmount,
            ActualCost = p.ActualCost,
            CostVariance = p.BudgetAmount.HasValue ? p.ActualCost - p.BudgetAmount.Value : 0,
            ProgressPercentage = p.BudgetHours.HasValue && p.BudgetHours.Value > 0
                ? Math.Round((p.ActualHours / p.BudgetHours.Value) * 100, 2)
                : 0
        }).ToList();

        var summary = new ProjectReportSummaryDto
        {
            TotalProjects = rows.Count,
            TotalBudgetHours = Math.Round(rows.Sum(r => r.BudgetHours ?? 0), 2),
            TotalActualHours = Math.Round(rows.Sum(r => r.ActualHours), 2),
            TotalBudgetAmount = Math.Round(rows.Sum(r => r.BudgetAmount ?? 0), 2),
            TotalActualCost = Math.Round(rows.Sum(r => r.ActualCost), 2),
            OnBudgetCount = rows.Count(r => r.CostVariance <= 0),
            OverBudgetCount = rows.Count(r => r.CostVariance > 0)
        };

        return new ProjectReportDto
        {
            Rows = rows,
            Summary = summary
        };
    }

    // ============ Workload Reports ============

    public async Task<WorkloadReportDto> GetWorkloadReportAsync(ReportRequestDto request)
    {
        var employees = await _context.Users
            .Where(u => u.IsActive && u.Role == "Employee")
            .Where(u => !request.DepartmentId.HasValue || u.DepartmentId == request.DepartmentId)
            .Include(u => u.Department)
            .ToListAsync();

        var rows = new List<WorkloadReportRowDto>();

        foreach (var emp in employees)
        {
            var assignments = await _context.ProjectAssignments
                .Where(a => a.UserId == emp.Id && a.Project.Status == "Active")
                .ToListAsync();

            var totalAllocation = assignments.Sum(a => a.AllocationPercentage);

            var actualHours = await _context.ProjectTimeEntries
                .Where(t => t.UserId == emp.Id &&
                           t.Date.Date >= request.StartDate.Date &&
                           t.Date.Date <= request.EndDate.Date)
                .SumAsync(t => t.Hours);

            var workloadStatus = totalAllocation < 80 ? "Underutilized"
                               : totalAllocation > 120 ? "Overloaded"
                               : "Optimal";

            rows.Add(new WorkloadReportRowDto
            {
                UserId = emp.Id,
                EmployeeName = $"{emp.FirstName} {emp.LastName}",
                Department = emp.Department?.Name ?? "N/A",
                ActiveProjects = assignments.Count,
                TotalAllocatedHours = (decimal)totalAllocation,
                ActualHoursWorked = Math.Round(actualHours, 2),
                AllocationPercentage = totalAllocation,
                WorkloadStatus = workloadStatus
            });
        }

        var summary = new WorkloadReportSummaryDto
        {
            TotalEmployees = rows.Count,
            Underutilized = rows.Count(r => r.WorkloadStatus == "Underutilized"),
            Optimal = rows.Count(r => r.WorkloadStatus == "Optimal"),
            Overloaded = rows.Count(r => r.WorkloadStatus == "Overloaded"),
            AverageAllocation = rows.Any() ? Math.Round((decimal)rows.Average(r => r.AllocationPercentage), 2) : 0
        };

        return new WorkloadReportDto
        {
            Rows = rows,
            Summary = summary
        };
    }

    // ============ Chart Data ============

    public async Task<ChartDataDto> GetChartDataAsync(string chartType, ReportRequestDto request)
    {
        return chartType.ToLower() switch
        {
            "attendance_trend" => await GetAttendanceTrendChartAsync(request),
            "leave_by_type" => await GetLeaveByTypeChartAsync(request),
            "project_budget" => await GetProjectBudgetChartAsync(request),
            "department_attendance" => await GetDepartmentAttendanceChartAsync(request),
            _ => throw new ArgumentException($"Unknown chart type: {chartType}")
        };
    }

    private async Task<ChartDataDto> GetAttendanceTrendChartAsync(ReportRequestDto request)
    {
        var trend = await GetAttendanceTrendAsync(request.StartDate, request.EndDate);

        return new ChartDataDto
        {
            ChartType = "Line",
            Title = "Attendance Trend",
            Labels = trend.Select(t => t.Label).ToList(),
            Datasets = new List<ChartDatasetDto>
            {
                new()
                {
                    Label = "Present Employees",
                    Data = trend.Select(t => t.Value).ToList(),
                    BackgroundColor = "rgba(59, 130, 246, 0.2)",
                    BorderColor = "rgb(59, 130, 246)"
                }
            }
        };
    }

    private async Task<ChartDataDto> GetLeaveByTypeChartAsync(ReportRequestDto request)
    {
        var leaveData = await _context.LeaveRequests
            .Where(l => l.Status == "Approved" &&
                       l.StartDate >= request.StartDate &&
                       l.EndDate <= request.EndDate)
            .Include(l => l.LeaveType)
            .GroupBy(l => new { l.LeaveType.Name, l.LeaveType.Color })
            .Select(g => new
            {
                g.Key.Name,
                g.Key.Color,
                TotalDays = g.Sum(l => l.TotalDays)
            })
            .ToListAsync();

        return new ChartDataDto
        {
            ChartType = "Pie",
            Title = "Leave by Type",
            Labels = leaveData.Select(l => l.Name).ToList(),
            Datasets = new List<ChartDatasetDto>
            {
                new()
                {
                    Label = "Days",
                    Data = leaveData.Select(l => l.TotalDays).ToList(),
                    BackgroundColor = string.Join(",", leaveData.Select(l => l.Color))
                }
            }
        };
    }

    private async Task<ChartDataDto> GetProjectBudgetChartAsync(ReportRequestDto request)
    {
        var projects = await _context.Projects
            .Where(p => p.Status == "Active" && p.BudgetAmount.HasValue)
            .Take(10)
            .ToListAsync();

        return new ChartDataDto
        {
            ChartType = "Bar",
            Title = "Project Budget vs Actual",
            Labels = projects.Select(p => p.Code).ToList(),
            Datasets = new List<ChartDatasetDto>
            {
                new()
                {
                    Label = "Budget",
                    Data = projects.Select(p => p.BudgetAmount ?? 0).ToList(),
                    BackgroundColor = "rgba(34, 197, 94, 0.5)"
                },
                new()
                {
                    Label = "Actual",
                    Data = projects.Select(p => p.ActualCost).ToList(),
                    BackgroundColor = "rgba(239, 68, 68, 0.5)"
                }
            }
        };
    }

    private async Task<ChartDataDto> GetDepartmentAttendanceChartAsync(ReportRequestDto request)
    {
        var departments = await _context.Departments.ToListAsync();
        var data = new List<decimal>();

        foreach (var dept in departments)
        {
            var employeeCount = await _context.Users
                .Where(u => u.DepartmentId == dept.Id && u.IsActive && u.Role == "Employee")
                .CountAsync();

            var presentCount = await _context.WorkSessions
                .Where(t => t.Date.Date >= request.StartDate.Date &&
                           t.Date.Date <= request.EndDate.Date &&
                           t.User.DepartmentId == dept.Id)
                .Select(t => t.UserId)
                .Distinct()
                .CountAsync();

            var rate = employeeCount > 0 ? (decimal)presentCount / employeeCount * 100 : 0;
            data.Add(Math.Round(rate, 2));
        }

        return new ChartDataDto
        {
            ChartType = "Bar",
            Title = "Department Attendance Rate",
            Labels = departments.Select(d => d.Name).ToList(),
            Datasets = new List<ChartDatasetDto>
            {
                new()
                {
                    Label = "Attendance Rate (%)",
                    Data = data,
                    BackgroundColor = "rgba(59, 130, 246, 0.5)"
                }
            }
        };
    }

    // ============ Utilities ============

    private int GetWorkingDays(DateTime start, DateTime end)
    {
        int workingDays = 0;
        var current = start.Date;

        while (current <= end.Date)
        {
            if (current.DayOfWeek != DayOfWeek.Saturday &&
                current.DayOfWeek != DayOfWeek.Sunday)
            {
                workingDays++;
            }
            current = current.AddDays(1);
        }

        return workingDays;
    }

    private int GetWorkingDaysInMonth(DateTime date)
    {
        var firstDay = new DateTime(date.Year, date.Month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);
        return GetWorkingDays(firstDay, lastDay);
    }
}
