namespace BadgeSystem.API.Models.DTOs;

public class WorkSessionDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public DateTime EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public int? Duration { get; set; }
    public string DurationFormatted { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsOpen { get; set; }
}
