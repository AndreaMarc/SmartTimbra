namespace BadgeSystem.API.Models.Entities;

public class OvertimeRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public DateTime Date { get; set; }
    public int ExpectedMinutes { get; set; }
    public int ActualMinutes { get; set; }
    public int OvertimeMinutes { get; set; }
    public bool IsApproved { get; set; } = false;
    public int? ApprovedById { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public User? ApprovedBy { get; set; }
}
