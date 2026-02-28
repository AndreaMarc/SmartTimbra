namespace BadgeSystem.API.Models.DTOs;

public class TimeEntryDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string EntryType { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string BadgeType { get; set; } = string.Empty;
    public string BadgeCode { get; set; } = string.Empty;
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? DeviceInfo { get; set; }
}
