namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Project Assignment - Assegnazione dipendente a progetto
/// </summary>
public class ProjectAssignment
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public int UserId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string? Role { get; set; } // Developer, Designer, PM, QA, ecc.

    public decimal? HourlyRate { get; set; } // Tariffa specifica per questo assegnamento

    public int AllocationPercentage { get; set; } = 100; // % allocazione (100 = full-time, 50 = part-time)

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Project Project { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
