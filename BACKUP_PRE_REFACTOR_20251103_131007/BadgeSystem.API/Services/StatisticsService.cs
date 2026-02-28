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
