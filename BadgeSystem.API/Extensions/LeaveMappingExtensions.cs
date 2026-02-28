using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;

namespace BadgeSystem.API.Extensions;

/// <summary>
/// Extension methods for Leave entity to DTO mapping
/// Centralizes mapping logic to reduce code duplication
/// </summary>
public static class LeaveMappingExtensions
{
    /// <summary>
    /// Maps LeaveRequest entity to LeaveRequestDto
    /// </summary>
    public static LeaveRequestDto ToDto(this LeaveRequest request)
    {
        return new LeaveRequestDto
        {
            Id = request.Id,
            UserId = request.UserId,
            UserFullName = request.User?.FullName ?? "",
            UserBadgeCode = request.User?.BadgeCode ?? "",
            DepartmentName = request.User?.Department?.Name,
            LeaveTypeId = request.LeaveTypeId,
            LeaveTypeName = request.LeaveType?.Name ?? "",
            LeaveTypeColor = request.LeaveType?.Color ?? "#3B82F6",
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalDays = request.TotalDays,
            TotalHours = request.TotalHours,
            IsHalfDay = request.IsHalfDay,
            HalfDayPeriod = request.HalfDayPeriod,
            Reason = request.Reason,
            Status = request.Status,
            RequestDate = request.RequestDate,
            ApprovedDate = request.ApprovedDate,
            ApprovedByUserId = request.ApprovedByUserId,
            ApprovedByFullName = request.ApprovedByUser?.FullName,
            ManagerNotes = request.ManagerNotes,
            RejectionReason = request.RejectionReason,
            HasAttachment = !string.IsNullOrEmpty(request.AttachmentPath),
            AttachmentFileName = request.AttachmentFileName
        };
    }

    /// <summary>
    /// Maps LeaveBalance entity to LeaveBalanceDto
    /// </summary>
    public static LeaveBalanceDto ToDto(this LeaveBalance balance)
    {
        return new LeaveBalanceDto
        {
            Id = balance.Id,
            UserId = balance.UserId,
            UserFullName = balance.User?.FullName ?? "",
            UserBadgeCode = balance.User?.BadgeCode ?? "",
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

    /// <summary>
    /// Maps LeaveType entity to LeaveTypeDto
    /// </summary>
    public static LeaveTypeDto ToDto(this LeaveType leaveType)
    {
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
            RequestCount = 0 // Will be calculated separately if needed
        };
    }

    /// <summary>
    /// Maps PublicHoliday entity to PublicHolidayDto
    /// </summary>
    public static PublicHolidayDto ToDto(this PublicHoliday holiday)
    {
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

    /// <summary>
    /// Maps LeaveRequest to LeaveCalendarEventDto for calendar display
    /// </summary>
    public static LeaveCalendarEventDto ToCalendarEventDto(this LeaveRequest request)
    {
        return new LeaveCalendarEventDto
        {
            LeaveRequestId = request.Id,
            UserId = request.UserId,
            UserFullName = request.User?.FullName ?? "",
            UserBadgeCode = request.User?.BadgeCode ?? "",
            DepartmentName = request.User?.Department?.Name,
            LeaveTypeName = request.LeaveType?.Name ?? "",
            Color = request.LeaveType?.Color ?? "#3B82F6",
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalDays = request.TotalDays,
            Status = request.Status
        };
    }

    /// <summary>
    /// Maps collection of LeaveRequest entities to DTOs
    /// </summary>
    public static List<LeaveRequestDto> ToDtoList(this IEnumerable<LeaveRequest> requests)
    {
        return requests.Select(r => r.ToDto()).ToList();
    }

    /// <summary>
    /// Maps collection of LeaveBalance entities to DTOs
    /// </summary>
    public static List<LeaveBalanceDto> ToDtoList(this IEnumerable<LeaveBalance> balances)
    {
        return balances.Select(b => b.ToDto()).ToList();
    }

    /// <summary>
    /// Maps collection of LeaveType entities to DTOs
    /// </summary>
    public static List<LeaveTypeDto> ToDtoList(this IEnumerable<LeaveType> types)
    {
        return types.Select(t => t.ToDto()).ToList();
    }

    /// <summary>
    /// Maps collection of PublicHoliday entities to DTOs
    /// </summary>
    public static List<PublicHolidayDto> ToDtoList(this IEnumerable<PublicHoliday> holidays)
    {
        return holidays.Select(h => h.ToDto()).ToList();
    }

    /// <summary>
    /// Maps collection of LeaveRequest entities to calendar event DTOs
    /// </summary>
    public static List<LeaveCalendarEventDto> ToCalendarEventDtoList(this IEnumerable<LeaveRequest> requests)
    {
        return requests.Select(r => r.ToCalendarEventDto()).ToList();
    }
}
