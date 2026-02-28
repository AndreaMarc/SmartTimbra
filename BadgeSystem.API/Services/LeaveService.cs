using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class LeaveService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<LeaveService> _logger;

    public LeaveService(ApplicationDbContext context, ILogger<LeaveService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ============ Leave Types ============

    public async Task<List<LeaveTypeDto>> GetAllLeaveTypesAsync(bool includeInactive = false)
    {
        var query = _context.LeaveTypes.AsQueryable();

        if (!includeInactive)
        {
            query = query.Where(t => t.IsActive);
        }

        var types = await query
            .OrderBy(t => t.Name)
            .ToListAsync();

        return types.Select(t => new LeaveTypeDto
        {
            Id = t.Id,
            Name = t.Name,
            Description = t.Description,
            Color = t.Color,
            RequiresApproval = t.RequiresApproval,
            IsPaid = t.IsPaid,
            CountsTowardsBalance = t.CountsTowardsBalance,
            RequiresAttachment = t.RequiresAttachment,
            MaxDaysPerRequest = t.MaxDaysPerRequest,
            MinDaysAdvanceNotice = t.MinDaysAdvanceNotice,
            IsActive = t.IsActive,
            RequestCount = t.LeaveRequests.Count
        }).ToList();
    }

    public async Task<LeaveTypeDto?> GetLeaveTypeByIdAsync(int id)
    {
        var type = await _context.LeaveTypes
            .Include(t => t.LeaveRequests)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (type == null) return null;

        return new LeaveTypeDto
        {
            Id = type.Id,
            Name = type.Name,
            Description = type.Description,
            Color = type.Color,
            RequiresApproval = type.RequiresApproval,
            IsPaid = type.IsPaid,
            CountsTowardsBalance = type.CountsTowardsBalance,
            RequiresAttachment = type.RequiresAttachment,
            MaxDaysPerRequest = type.MaxDaysPerRequest,
            MinDaysAdvanceNotice = type.MinDaysAdvanceNotice,
            IsActive = type.IsActive,
            RequestCount = type.LeaveRequests.Count
        };
    }

    public async Task<LeaveTypeDto> CreateLeaveTypeAsync(CreateLeaveTypeDto dto)
    {
        var leaveType = new LeaveType
        {
            Name = dto.Name,
            Description = dto.Description,
            Color = dto.Color,
            RequiresApproval = dto.RequiresApproval,
            IsPaid = dto.IsPaid,
            CountsTowardsBalance = dto.CountsTowardsBalance,
            RequiresAttachment = dto.RequiresAttachment,
            MaxDaysPerRequest = dto.MaxDaysPerRequest,
            MinDaysAdvanceNotice = dto.MinDaysAdvanceNotice,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.LeaveTypes.Add(leaveType);
        await _context.SaveChangesAsync();

        return new LeaveTypeDto
        {
            Id = leaveType.Id,
            Name = leaveType.Name,
            Description = leaveType.Description,
            Color = leaveType.Color,
            RequiresApproval = leaveType.RequiresApproval,
            IsPaid = leaveType.IsPaid,
            CountsTowardsBalance = leaveType.CountsTowardsBalance,
            RequiresAttachment = leaveType.RequiresAttachment,
            MaxDaysPerRequest = leaveType.MaxDaysPerRequest,
            MinDaysAdvanceNotice = leaveType.MinDaysAdvanceNotice,
            IsActive = leaveType.IsActive,
            RequestCount = 0
        };
    }

    public async Task<LeaveTypeDto?> UpdateLeaveTypeAsync(int id, UpdateLeaveTypeDto dto)
    {
        var leaveType = await _context.LeaveTypes.FindAsync(id);
        if (leaveType == null) return null;

        leaveType.Name = dto.Name;
        leaveType.Description = dto.Description;
        leaveType.Color = dto.Color;
        leaveType.RequiresApproval = dto.RequiresApproval;
        leaveType.IsPaid = dto.IsPaid;
        leaveType.CountsTowardsBalance = dto.CountsTowardsBalance;
        leaveType.RequiresAttachment = dto.RequiresAttachment;
        leaveType.MaxDaysPerRequest = dto.MaxDaysPerRequest;
        leaveType.MinDaysAdvanceNotice = dto.MinDaysAdvanceNotice;
        leaveType.IsActive = dto.IsActive;
        leaveType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetLeaveTypeByIdAsync(id);
    }

    // ============ Leave Balance ============

    public async Task<List<LeaveBalanceDto>> GetAllLeaveBalancesAsync(int? year = null, int? departmentId = null)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;

        var query = _context.LeaveBalances
            .Include(b => b.User)
                .ThenInclude(u => u.Department)
            .Where(b => b.Year == targetYear);

        if (departmentId.HasValue)
        {
            query = query.Where(b => b.User.DepartmentId == departmentId.Value);
        }

        var balances = await query.ToListAsync();

        return balances.Select(MapToLeaveBalanceDto).ToList();
    }

    public async Task<LeaveBalanceDto?> GetLeaveBalanceByUserAsync(int userId, int? year = null)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;

        var balance = await _context.LeaveBalances
            .Include(b => b.User)
                .ThenInclude(u => u.Department)
            .FirstOrDefaultAsync(b => b.UserId == userId && b.Year == targetYear);

        if (balance == null)
        {
            // Auto-create balance for current year if doesn't exist
            balance = await CreateDefaultLeaveBalanceAsync(userId, targetYear);
        }

        return MapToLeaveBalanceDto(balance);
    }

    private async Task<LeaveBalance> CreateDefaultLeaveBalanceAsync(int userId, int year)
    {
        var balance = new LeaveBalance
        {
            UserId = userId,
            Year = year,
            VacationDaysTotal = 26,
            VacationDaysUsed = 0,
            VacationDaysPending = 0,
            VacationDaysPreviousYear = 0,
            VacationDaysPreviousYearUsed = 0,
            ROLHoursTotal = 104, // 13 giorni * 8 ore
            ROLHoursUsed = 0,
            ROLHoursPending = 0,
            PermitHoursTotal = 88, // 11 giorni * 8 ore (ex-festività)
            PermitHoursUsed = 0,
            PermitHoursPending = 0,
            OvertimeHoursAccumulated = 0,
            OvertimeHoursUsed = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.LeaveBalances.Add(balance);
        await _context.SaveChangesAsync();

        return balance;
    }

    public async Task<LeaveBalanceDto> CreateLeaveBalanceAsync(CreateLeaveBalanceDto dto)
    {
        var balance = new LeaveBalance
        {
            UserId = dto.UserId,
            Year = dto.Year,
            VacationDaysTotal = dto.VacationDaysTotal,
            VacationDaysPreviousYear = dto.VacationDaysPreviousYear,
            ROLHoursTotal = dto.ROLHoursTotal,
            PermitHoursTotal = dto.PermitHoursTotal,
            OvertimeHoursAccumulated = dto.OvertimeHoursAccumulated,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.LeaveBalances.Add(balance);
        await _context.SaveChangesAsync();

        return (await GetLeaveBalanceByUserAsync(dto.UserId, dto.Year))!;
    }

    public async Task<LeaveBalanceDto?> UpdateLeaveBalanceAsync(int id, UpdateLeaveBalanceDto dto)
    {
        var balance = await _context.LeaveBalances.FindAsync(id);
        if (balance == null) return null;

        balance.VacationDaysTotal = dto.VacationDaysTotal;
        balance.VacationDaysUsed = dto.VacationDaysUsed;
        balance.VacationDaysPreviousYear = dto.VacationDaysPreviousYear;
        balance.VacationDaysPreviousYearUsed = dto.VacationDaysPreviousYearUsed;
        balance.ROLHoursTotal = dto.ROLHoursTotal;
        balance.ROLHoursUsed = dto.ROLHoursUsed;
        balance.PermitHoursTotal = dto.PermitHoursTotal;
        balance.PermitHoursUsed = dto.PermitHoursUsed;
        balance.OvertimeHoursAccumulated = dto.OvertimeHoursAccumulated;
        balance.OvertimeHoursUsed = dto.OvertimeHoursUsed;
        balance.Notes = dto.Notes;
        balance.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToLeaveBalanceDto(balance);
    }

    // ============ Leave Requests ============

    public async Task<List<LeaveRequestDto>> GetAllLeaveRequestsAsync(
        int? userId = null,
        string? status = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int? departmentId = null)
    {
        var query = _context.LeaveRequests
            .Include(r => r.User)
                .ThenInclude(u => u.Department)
            .Include(r => r.LeaveType)
            .Include(r => r.ApprovedByUser)
            .AsQueryable();

        if (userId.HasValue)
            query = query.Where(r => r.UserId == userId.Value);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status == status);

        if (startDate.HasValue)
            query = query.Where(r => r.EndDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(r => r.StartDate <= endDate.Value);

        if (departmentId.HasValue)
            query = query.Where(r => r.User.DepartmentId == departmentId.Value);

        var requests = await query
            .OrderByDescending(r => r.RequestDate)
            .ToListAsync();

        return requests.Select(MapToLeaveRequestDto).ToList();
    }

    public async Task<LeaveRequestDto?> GetLeaveRequestByIdAsync(int id)
    {
        var request = await _context.LeaveRequests
            .Include(r => r.User)
                .ThenInclude(u => u.Department)
            .Include(r => r.LeaveType)
            .Include(r => r.ApprovedByUser)
            .FirstOrDefaultAsync(r => r.Id == id);

        return request == null ? null : MapToLeaveRequestDto(request);
    }

    public async Task<LeaveRequestDto> CreateLeaveRequestAsync(CreateLeaveRequestDto dto, int requestingUserId)
    {
        // Calculate working days
        var totalDays = CalculateWorkingDays(dto.StartDate, dto.EndDate);

        if (dto.IsHalfDay)
            totalDays = 0.5m;

        var request = new LeaveRequest
        {
            UserId = dto.UserId,
            LeaveTypeId = dto.LeaveTypeId,
            StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate.Date,
            TotalDays = totalDays,
            TotalHours = totalDays * 8, // Assuming 8-hour workday
            IsHalfDay = dto.IsHalfDay,
            HalfDayPeriod = dto.HalfDayPeriod,
            Reason = dto.Reason,
            Status = "Pending",
            RequestDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.LeaveRequests.Add(request);

        // Update pending balance
        await UpdatePendingBalanceAsync(dto.UserId, dto.LeaveTypeId, totalDays, isAdding: true);

        await _context.SaveChangesAsync();

        // Reload with navigation properties
        var createdRequest = await GetLeaveRequestByIdAsync(request.Id);
        if (createdRequest == null)
        {
            throw new Exception($"Failed to retrieve created leave request with ID {request.Id}");
        }

        return createdRequest;
    }

    public async Task<LeaveRequestDto?> UpdateLeaveRequestAsync(int id, UpdateLeaveRequestDto dto)
    {
        var request = await _context.LeaveRequests.FindAsync(id);
        if (request == null || request.Status != "Pending") return null;

        // Remove old pending balance
        await UpdatePendingBalanceAsync(request.UserId, request.LeaveTypeId, request.TotalDays, isAdding: false);

        var totalDays = CalculateWorkingDays(dto.StartDate, dto.EndDate);
        if (dto.IsHalfDay)
            totalDays = 0.5m;

        request.StartDate = dto.StartDate.Date;
        request.EndDate = dto.EndDate.Date;
        request.TotalDays = totalDays;
        request.TotalHours = totalDays * 8;
        request.IsHalfDay = dto.IsHalfDay;
        request.HalfDayPeriod = dto.HalfDayPeriod;
        request.Reason = dto.Reason;
        request.UpdatedAt = DateTime.UtcNow;

        // Add new pending balance
        await UpdatePendingBalanceAsync(request.UserId, request.LeaveTypeId, totalDays, isAdding: true);

        await _context.SaveChangesAsync();

        return await GetLeaveRequestByIdAsync(id);
    }

    public async Task<LeaveRequestDto?> ApproveLeaveRequestAsync(int id, int approvedByUserId, ApproveLeaveRequestDto dto)
    {
        var request = await _context.LeaveRequests.FindAsync(id);
        if (request == null || request.Status != "Pending") return null;

        request.Status = "Approved";
        request.ApprovedByUserId = approvedByUserId;
        request.ApprovedDate = DateTime.UtcNow;
        request.ManagerNotes = dto.ManagerNotes;
        request.UpdatedAt = DateTime.UtcNow;

        // Move from pending to used balance
        await UpdatePendingBalanceAsync(request.UserId, request.LeaveTypeId, request.TotalDays, isAdding: false);
        await UpdateUsedBalanceAsync(request.UserId, request.LeaveTypeId, request.TotalDays, request.TotalHours, isAdding: true);

        await _context.SaveChangesAsync();

        return await GetLeaveRequestByIdAsync(id);
    }

    public async Task<LeaveRequestDto?> RejectLeaveRequestAsync(int id, int rejectedByUserId, RejectLeaveRequestDto dto)
    {
        var request = await _context.LeaveRequests.FindAsync(id);
        if (request == null || request.Status != "Pending") return null;

        request.Status = "Rejected";
        request.ApprovedByUserId = rejectedByUserId;
        request.ApprovedDate = DateTime.UtcNow;
        request.RejectionReason = dto.RejectionReason;
        request.UpdatedAt = DateTime.UtcNow;

        // Remove from pending balance
        await UpdatePendingBalanceAsync(request.UserId, request.LeaveTypeId, request.TotalDays, isAdding: false);

        await _context.SaveChangesAsync();

        return await GetLeaveRequestByIdAsync(id);
    }

    public async Task<bool> CancelLeaveRequestAsync(int id, int userId)
    {
        var request = await _context.LeaveRequests.FindAsync(id);
        if (request == null || request.UserId != userId) return false;

        if (request.Status == "Pending")
        {
            await UpdatePendingBalanceAsync(request.UserId, request.LeaveTypeId, request.TotalDays, isAdding: false);
        }
        else if (request.Status == "Approved")
        {
            await UpdateUsedBalanceAsync(request.UserId, request.LeaveTypeId, request.TotalDays, request.TotalHours, isAdding: false);
        }

        request.Status = "Cancelled";
        request.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteLeaveRequestAsync(int id)
    {
        var request = await _context.LeaveRequests.FindAsync(id);
        if (request == null) return false;

        _context.LeaveRequests.Remove(request);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============ Dashboard ============

    public async Task<LeaveDashboardDto> GetDashboardAsync(int? departmentId = null)
    {
        var query = _context.Users.AsQueryable();
        if (departmentId.HasValue)
            query = query.Where(u => u.DepartmentId == departmentId.Value);

        var totalEmployees = await query.CountAsync();

        var requestsQuery = _context.LeaveRequests
            .Include(r => r.User)
                .ThenInclude(u => u.Department)
            .Include(r => r.LeaveType)
            .AsQueryable();

        if (departmentId.HasValue)
            requestsQuery = requestsQuery.Where(r => r.User.DepartmentId == departmentId.Value);

        var today = DateTime.UtcNow.Date;
        var startOfMonth = new DateTime(today.Year, today.Month, 1);
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek + 1);

        var pendingRequests = await requestsQuery
            .Where(r => r.Status == "Pending")
            .OrderBy(r => r.RequestDate)
            .ToListAsync();

        var approvedThisMonth = await requestsQuery
            .Where(r => r.Status == "Approved" && r.ApprovedDate >= startOfMonth)
            .CountAsync();

        var onLeaveToday = await requestsQuery
            .Where(r => r.Status == "Approved" && r.StartDate <= today && r.EndDate >= today)
            .ToListAsync();

        var onLeaveThisWeek = await requestsQuery
            .Where(r => r.Status == "Approved" && r.StartDate <= startOfWeek.AddDays(6) && r.EndDate >= startOfWeek)
            .CountAsync();

        var upcomingLeaves = await requestsQuery
            .Where(r => r.Status == "Approved" && r.StartDate > today && r.StartDate <= today.AddDays(30))
            .OrderBy(r => r.StartDate)
            .Take(10)
            .ToListAsync();

        var balancesQuery = _context.LeaveBalances
            .Where(b => b.Year == today.Year);

        if (departmentId.HasValue)
        {
            var userIds = await query.Select(u => u.Id).ToListAsync();
            balancesQuery = balancesQuery.Where(b => userIds.Contains(b.UserId));
        }

        // Calculate average on client-side since VacationDaysRemaining is a computed property
        var balancesList = await balancesQuery.ToListAsync();
        var avgVacationRemaining = balancesList.Any()
            ? (double)balancesList.Average(b => b.VacationDaysRemaining)
            : 0;

        var leaveTypeStats = await _context.LeaveRequests
            .Where(r => r.Status == "Approved")
            .GroupBy(r => new { r.LeaveTypeId, r.LeaveType.Name, r.LeaveType.Color })
            .Select(g => new LeaveTypeStatsDto
            {
                LeaveTypeId = g.Key.LeaveTypeId,
                LeaveTypeName = g.Key.Name,
                Color = g.Key.Color,
                RequestCount = g.Count(),
                TotalDays = g.Sum(r => r.TotalDays)
            })
            .ToListAsync();

        return new LeaveDashboardDto
        {
            TotalEmployees = totalEmployees,
            PendingRequests = pendingRequests.Count,
            ApprovedRequestsThisMonth = approvedThisMonth,
            OnLeaveToday = onLeaveToday.Count,
            OnLeaveThisWeek = onLeaveThisWeek,
            AverageVacationDaysRemaining = (decimal)avgVacationRemaining,
            PendingRequestsList = pendingRequests.Select(MapToLeaveRequestDto).ToList(),
            UpcomingLeavesList = upcomingLeaves.Select(MapToLeaveRequestDto).ToList(),
            OnLeaveTodayList = onLeaveToday.Select(MapToLeaveRequestDto).ToList(),
            LeaveTypeStats = leaveTypeStats
        };
    }

    public async Task<List<LeaveCalendarEventDto>> GetCalendarEventsAsync(DateTime startDate, DateTime endDate, int? departmentId = null, int? employeeGroupId = null)
    {
        var query = _context.LeaveRequests
            .Include(r => r.User)
                .ThenInclude(u => u.Department)
            .Include(r => r.User)
                .ThenInclude(u => u.UserGroups)
            .Include(r => r.LeaveType)
            .Where(r => r.Status == "Approved" && r.StartDate <= endDate && r.EndDate >= startDate);

        if (departmentId.HasValue)
            query = query.Where(r => r.User.DepartmentId == departmentId.Value);

        if (employeeGroupId.HasValue)
            query = query.Where(r => r.User.UserGroups.Any(ug => ug.EmployeeGroupId == employeeGroupId.Value));

        var events = await query.ToListAsync();

        return events.Select(e => new LeaveCalendarEventDto
        {
            LeaveRequestId = e.Id,
            UserId = e.UserId,
            UserFullName = $"{e.User.FirstName} {e.User.LastName}",
            UserBadgeCode = e.User.BadgeCode,
            DepartmentName = e.User.Department?.Name,
            LeaveTypeName = e.LeaveType.Name,
            Color = e.LeaveType.Color,
            StartDate = e.StartDate,
            EndDate = e.EndDate,
            TotalDays = e.TotalDays,
            Status = e.Status
        }).ToList();
    }

    // ============ Public Holidays ============

    public async Task<List<PublicHolidayDto>> GetPublicHolidaysAsync(int? year = null)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;

        var holidays = await _context.PublicHolidays
            .Where(h => h.Year == targetYear)
            .OrderBy(h => h.Date)
            .ToListAsync();

        return holidays.Select(h => new PublicHolidayDto
        {
            Id = h.Id,
            Name = h.Name,
            Date = h.Date,
            Year = h.Year,
            IsRecurring = h.IsRecurring,
            IsNational = h.IsNational,
            Description = h.Description
        }).ToList();
    }

    public async Task<PublicHolidayDto> CreatePublicHolidayAsync(CreatePublicHolidayDto dto)
    {
        var holiday = new PublicHoliday
        {
            Name = dto.Name,
            Date = dto.Date.Date,
            Year = dto.Date.Year,
            IsRecurring = dto.IsRecurring,
            RecurringMonth = dto.IsRecurring ? dto.Date.Month : null,
            RecurringDay = dto.IsRecurring ? dto.Date.Day : null,
            IsNational = dto.IsNational,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.PublicHolidays.Add(holiday);
        await _context.SaveChangesAsync();

        return new PublicHolidayDto
        {
            Id = holiday.Id,
            Name = holiday.Name,
            Date = holiday.Date,
            Year = holiday.Year,
            IsRecurring = holiday.IsRecurring,
            IsNational = holiday.IsNational,
            Description = holiday.Description
        };
    }

    public async Task<bool> DeletePublicHolidayAsync(int id)
    {
        var holiday = await _context.PublicHolidays.FindAsync(id);
        if (holiday == null) return false;

        _context.PublicHolidays.Remove(holiday);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============ Helper Methods ============

    private decimal CalculateWorkingDays(DateTime startDate, DateTime endDate)
    {
        decimal workingDays = 0;
        var currentDate = startDate.Date;

        while (currentDate <= endDate.Date)
        {
            if (currentDate.DayOfWeek != DayOfWeek.Saturday && currentDate.DayOfWeek != DayOfWeek.Sunday)
            {
                // Check if it's a public holiday
                var isHoliday = _context.PublicHolidays
                    .Any(h => h.Date.Date == currentDate.Date);

                if (!isHoliday)
                    workingDays++;
            }

            currentDate = currentDate.AddDays(1);
        }

        return workingDays;
    }

    private async Task UpdatePendingBalanceAsync(int userId, int leaveTypeId, decimal days, bool isAdding)
    {
        var year = DateTime.UtcNow.Year;
        var balance = await _context.LeaveBalances
            .FirstOrDefaultAsync(b => b.UserId == userId && b.Year == year);

        if (balance == null) return;

        var leaveType = await _context.LeaveTypes.FindAsync(leaveTypeId);
        if (leaveType == null || !leaveType.CountsTowardsBalance) return;

        var delta = isAdding ? days : -days;

        // Simplified - assumes vacation days for now
        if (leaveType.Name.Contains("Ferie", StringComparison.OrdinalIgnoreCase))
        {
            balance.VacationDaysPending += delta;
        }

        balance.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private async Task UpdateUsedBalanceAsync(int userId, int leaveTypeId, decimal days, decimal hours, bool isAdding)
    {
        var year = DateTime.UtcNow.Year;
        var balance = await _context.LeaveBalances
            .FirstOrDefaultAsync(b => b.UserId == userId && b.Year == year);

        if (balance == null) return;

        var leaveType = await _context.LeaveTypes.FindAsync(leaveTypeId);
        if (leaveType == null || !leaveType.CountsTowardsBalance) return;

        var daysDelta = isAdding ? days : -days;
        var hoursDelta = isAdding ? hours : -hours;

        if (leaveType.Name.Contains("Ferie", StringComparison.OrdinalIgnoreCase))
        {
            balance.VacationDaysUsed += daysDelta;
        }
        else if (leaveType.Name.Contains("ROL", StringComparison.OrdinalIgnoreCase))
        {
            balance.ROLHoursUsed += hoursDelta;
        }
        else if (leaveType.Name.Contains("Permess", StringComparison.OrdinalIgnoreCase))
        {
            balance.PermitHoursUsed += hoursDelta;
        }

        balance.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private LeaveBalanceDto MapToLeaveBalanceDto(LeaveBalance balance)
    {
        return new LeaveBalanceDto
        {
            Id = balance.Id,
            UserId = balance.UserId,
            UserFullName = $"{balance.User.FirstName} {balance.User.LastName}",
            UserBadgeCode = balance.User.BadgeCode,
            Year = balance.Year,
            VacationDaysTotal = balance.VacationDaysTotal,
            VacationDaysUsed = balance.VacationDaysUsed,
            VacationDaysRemaining = balance.VacationDaysRemaining,
            VacationDaysPending = balance.VacationDaysPending,
            VacationDaysPreviousYear = balance.VacationDaysPreviousYear,
            VacationDaysPreviousYearUsed = balance.VacationDaysPreviousYearUsed,
            ROLHoursTotal = balance.ROLHoursTotal,
            ROLHoursUsed = balance.ROLHoursUsed,
            ROLHoursRemaining = balance.ROLHoursRemaining,
            ROLHoursPending = balance.ROLHoursPending,
            PermitHoursTotal = balance.PermitHoursTotal,
            PermitHoursUsed = balance.PermitHoursUsed,
            PermitHoursRemaining = balance.PermitHoursRemaining,
            PermitHoursPending = balance.PermitHoursPending,
            OvertimeHoursAccumulated = balance.OvertimeHoursAccumulated,
            OvertimeHoursUsed = balance.OvertimeHoursUsed,
            OvertimeHoursRemaining = balance.OvertimeHoursRemaining,
            Notes = balance.Notes
        };
    }

    private LeaveRequestDto MapToLeaveRequestDto(LeaveRequest request)
    {
        return new LeaveRequestDto
        {
            Id = request.Id,
            UserId = request.UserId,
            UserFullName = $"{request.User.FirstName} {request.User.LastName}",
            UserBadgeCode = request.User.BadgeCode,
            DepartmentName = request.User.Department?.Name,
            LeaveTypeId = request.LeaveTypeId,
            LeaveTypeName = request.LeaveType.Name,
            LeaveTypeColor = request.LeaveType.Color,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalDays = request.TotalDays,
            TotalHours = request.TotalHours,
            IsHalfDay = request.IsHalfDay,
            HalfDayPeriod = request.HalfDayPeriod,
            Reason = request.Reason,
            Status = request.Status,
            ApprovedByUserId = request.ApprovedByUserId,
            ApprovedByFullName = request.ApprovedByUser != null
                ? $"{request.ApprovedByUser.FirstName} {request.ApprovedByUser.LastName}"
                : null,
            ApprovedDate = request.ApprovedDate,
            ManagerNotes = request.ManagerNotes,
            RejectionReason = request.RejectionReason,
            HasAttachment = !string.IsNullOrEmpty(request.AttachmentPath),
            AttachmentFileName = request.AttachmentFileName,
            RequestDate = request.RequestDate
        };
    }
}
