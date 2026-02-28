namespace BadgeSystem.API.Models.Entities;

public class WorkScheduleRule
{
    public int Id { get; set; }
    public int WorkScheduleId { get; set; }
    public int DayOfWeek { get; set; } // 1=Monday, 7=Sunday
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public TimeSpan? BreakStart { get; set; }
    public TimeSpan? BreakEnd { get; set; }
    public decimal ExpectedHours { get; set; }
    public bool IsWorkingDay { get; set; } = true;

    // Navigation properties
    public WorkSchedule WorkSchedule { get; set; } = null!;
}
