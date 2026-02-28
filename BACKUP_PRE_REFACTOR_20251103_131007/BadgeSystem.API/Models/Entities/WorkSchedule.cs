namespace BadgeSystem.API.Models.Entities;

public class WorkSchedule
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public decimal WeeklyHours { get; set; } = 40.00m;
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<WorkScheduleRule> Rules { get; set; } = new List<WorkScheduleRule>();
}
