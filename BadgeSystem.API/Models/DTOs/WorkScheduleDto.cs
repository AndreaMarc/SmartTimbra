namespace BadgeSystem.API.Models.DTOs;

public class WorkScheduleDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public decimal WeeklyHours { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public List<WorkScheduleRuleDto> Rules { get; set; } = new List<WorkScheduleRuleDto>();
}

public class WorkScheduleRuleDto
{
    public int Id { get; set; }
    public int WorkScheduleId { get; set; }
    public int DayOfWeek { get; set; } // 1=Monday, 7=Sunday
    public string DayName { get; set; } = string.Empty;
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public TimeSpan? BreakStart { get; set; }
    public TimeSpan? BreakEnd { get; set; }
    public decimal ExpectedHours { get; set; }
    public bool IsWorkingDay { get; set; }
}

public class CreateWorkScheduleRequest
{
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal WeeklyHours { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public List<CreateWorkScheduleRuleRequest> Rules { get; set; } = new List<CreateWorkScheduleRuleRequest>();
}

public class CreateWorkScheduleRuleRequest
{
    public int DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public TimeSpan? BreakStart { get; set; }
    public TimeSpan? BreakEnd { get; set; }
    public decimal ExpectedHours { get; set; }
    public bool IsWorkingDay { get; set; } = true;
}

public class UpdateWorkScheduleRequest
{
    public string? Name { get; set; }
    public decimal? WeeklyHours { get; set; }
    public DateTime? EffectiveTo { get; set; }
}
