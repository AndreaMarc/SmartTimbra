namespace BadgeSystem.API.Models.Entities;

public class HRSettings
{
    public int Id { get; set; }
    public bool IsEnabled { get; set; } = false;
    public int OvertimeThresholdMinutes { get; set; } = 0;
    public int WeeklyWorkHours { get; set; } = 40;
    public int DailyWorkHours { get; set; } = 8;
    public int BreakMinutes { get; set; } = 60;
    public string OvertimeCalculationMode { get; set; } = "daily"; // "daily" or "weekly"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
