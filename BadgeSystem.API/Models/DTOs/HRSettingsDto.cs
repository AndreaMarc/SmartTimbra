namespace BadgeSystem.API.Models.DTOs;

public class HRSettingsDto
{
    public int Id { get; set; }
    public bool IsEnabled { get; set; }
    public int OvertimeThresholdMinutes { get; set; }
    public int WeeklyWorkHours { get; set; }
    public int DailyWorkHours { get; set; }
    public int BreakMinutes { get; set; }
    public string OvertimeCalculationMode { get; set; } = string.Empty;
}

public class UpdateHRSettingsRequest
{
    public bool? IsEnabled { get; set; }
    public int? OvertimeThresholdMinutes { get; set; }
    public int? WeeklyWorkHours { get; set; }
    public int? DailyWorkHours { get; set; }
    public int? BreakMinutes { get; set; }
    public string? OvertimeCalculationMode { get; set; }
}
