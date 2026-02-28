namespace BadgeSystem.API.Models.Entities;

public class WorkloadAlert
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string AlertType { get; set; } = string.Empty; // "overtime", "consecutive_days", "weekend_work", "night_shift"
    public string Severity { get; set; } = "warning"; // "info", "warning", "critical"
    public string Description { get; set; } = string.Empty;
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public decimal? MetricValue { get; set; }
    public decimal? ThresholdValue { get; set; }
    public bool IsAcknowledged { get; set; } = false;
    public int? AcknowledgedById { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public User? AcknowledgedBy { get; set; }
}
