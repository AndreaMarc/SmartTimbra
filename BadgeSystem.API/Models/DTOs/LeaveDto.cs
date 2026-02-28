namespace BadgeSystem.API.Models.DTOs;

// ============ Leave Type DTOs ============

public class LeaveTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = "#3b82f6";
    public bool RequiresApproval { get; set; }
    public bool IsPaid { get; set; }
    public bool CountsTowardsBalance { get; set; }
    public bool RequiresAttachment { get; set; }
    public int? MaxDaysPerRequest { get; set; }
    public int? MinDaysAdvanceNotice { get; set; }
    public bool IsActive { get; set; }
    public int RequestCount { get; set; }
}

public class CreateLeaveTypeDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = "#3b82f6";
    public bool RequiresApproval { get; set; } = true;
    public bool IsPaid { get; set; } = true;
    public bool CountsTowardsBalance { get; set; } = true;
    public bool RequiresAttachment { get; set; } = false;
    public int? MaxDaysPerRequest { get; set; }
    public int? MinDaysAdvanceNotice { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateLeaveTypeDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Color { get; set; } = "#3b82f6";
    public bool RequiresApproval { get; set; }
    public bool IsPaid { get; set; }
    public bool CountsTowardsBalance { get; set; }
    public bool RequiresAttachment { get; set; }
    public int? MaxDaysPerRequest { get; set; }
    public int? MinDaysAdvanceNotice { get; set; }
    public bool IsActive { get; set; }
}

// ============ Leave Balance DTOs ============

public class LeaveBalanceDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string UserBadgeCode { get; set; } = string.Empty;
    public int Year { get; set; }

    // Ferie
    public decimal VacationDaysTotal { get; set; }
    public decimal VacationDaysUsed { get; set; }
    public decimal VacationDaysRemaining { get; set; }
    public decimal VacationDaysPending { get; set; }
    public decimal VacationDaysPreviousYear { get; set; }
    public decimal VacationDaysPreviousYearUsed { get; set; }

    // ROL
    public decimal ROLHoursTotal { get; set; }
    public decimal ROLHoursUsed { get; set; }
    public decimal ROLHoursRemaining { get; set; }
    public decimal ROLHoursPending { get; set; }

    // Permessi
    public decimal PermitHoursTotal { get; set; }
    public decimal PermitHoursUsed { get; set; }
    public decimal PermitHoursRemaining { get; set; }
    public decimal PermitHoursPending { get; set; }

    // Banca ore
    public decimal OvertimeHoursAccumulated { get; set; }
    public decimal OvertimeHoursUsed { get; set; }
    public decimal OvertimeHoursRemaining { get; set; }

    public string? Notes { get; set; }
}

public class CreateLeaveBalanceDto
{
    public int UserId { get; set; }
    public int Year { get; set; }
    public decimal VacationDaysTotal { get; set; } = 26;
    public decimal VacationDaysPreviousYear { get; set; } = 0;
    public decimal ROLHoursTotal { get; set; } = 0;
    public decimal PermitHoursTotal { get; set; } = 0;
    public decimal OvertimeHoursAccumulated { get; set; } = 0;
    public string? Notes { get; set; }
}

public class UpdateLeaveBalanceDto
{
    public decimal VacationDaysTotal { get; set; }
    public decimal VacationDaysUsed { get; set; }
    public decimal VacationDaysPreviousYear { get; set; }
    public decimal VacationDaysPreviousYearUsed { get; set; }
    public decimal ROLHoursTotal { get; set; }
    public decimal ROLHoursUsed { get; set; }
    public decimal PermitHoursTotal { get; set; }
    public decimal PermitHoursUsed { get; set; }
    public decimal OvertimeHoursAccumulated { get; set; }
    public decimal OvertimeHoursUsed { get; set; }
    public string? Notes { get; set; }
}

// ============ Leave Request DTOs ============

public class LeaveRequestDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string UserBadgeCode { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public string LeaveTypeColor { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalDays { get; set; }
    public decimal TotalHours { get; set; }
    public bool IsHalfDay { get; set; }
    public string? HalfDayPeriod { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int? ApprovedByUserId { get; set; }
    public string? ApprovedByFullName { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public string? ManagerNotes { get; set; }
    public string? RejectionReason { get; set; }
    public bool HasAttachment { get; set; }
    public string? AttachmentFileName { get; set; }
    public DateTime RequestDate { get; set; }
}

public class CreateLeaveRequestDto
{
    public int UserId { get; set; }
    public int LeaveTypeId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsHalfDay { get; set; } = false;
    public string? HalfDayPeriod { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class UpdateLeaveRequestDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsHalfDay { get; set; }
    public string? HalfDayPeriod { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class ApproveLeaveRequestDto
{
    public string? ManagerNotes { get; set; }
}

public class RejectLeaveRequestDto
{
    public string RejectionReason { get; set; } = string.Empty;
}

// ============ Dashboard & Reports DTOs ============

public class LeaveDashboardDto
{
    public int TotalEmployees { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedRequestsThisMonth { get; set; }
    public int OnLeaveToday { get; set; }
    public int OnLeaveThisWeek { get; set; }
    public decimal AverageVacationDaysRemaining { get; set; }
    public List<LeaveRequestDto> PendingRequestsList { get; set; } = new();
    public List<LeaveRequestDto> UpcomingLeavesList { get; set; } = new();
    public List<LeaveRequestDto> OnLeaveTodayList { get; set; } = new();
    public List<LeaveTypeStatsDto> LeaveTypeStats { get; set; } = new();
}

public class LeaveTypeStatsDto
{
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public int RequestCount { get; set; }
    public decimal TotalDays { get; set; }
}

public class LeaveCalendarEventDto
{
    public int LeaveRequestId { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string UserBadgeCode { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public string LeaveTypeName { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal TotalDays { get; set; }
    public string Status { get; set; } = string.Empty;
}

// ============ Public Holiday DTOs ============

public class PublicHolidayDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int Year { get; set; }
    public bool IsRecurring { get; set; }
    public bool IsNational { get; set; }
    public string? Description { get; set; }
}

public class CreatePublicHolidayDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsRecurring { get; set; } = true;
    public bool IsNational { get; set; } = true;
    public string? Description { get; set; }
}

public class UpdatePublicHolidayDto
{
    public string Name { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsRecurring { get; set; }
    public bool IsNational { get; set; }
    public string? Description { get; set; }
}
