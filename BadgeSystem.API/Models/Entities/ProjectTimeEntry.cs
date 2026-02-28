namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Project Time Entry - Registrazione ore per progetto/commessa
/// </summary>
public class ProjectTimeEntry
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public int UserId { get; set; }

    public DateTime Date { get; set; }

    public decimal Hours { get; set; }

    public string? Description { get; set; } // Descrizione attività svolta

    public bool IsBillable { get; set; } = true;

    public decimal? BillingRate { get; set; } // Tariffa fatturazione

    public decimal? Cost { get; set; } // Costo (hours * rate)

    public int? TaskId { get; set; } // Link a task specifico (opzionale)

    public int? ApprovedByUserId { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

    public int? TimeEntryId { get; set; } // Link a timbratura badge (opzionale)

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Project Project { get; set; } = null!;
    public virtual User User { get; set; } = null!;
    public virtual ProjectTask? Task { get; set; }
    public virtual User? ApprovedByUser { get; set; }
    public virtual TimeEntry? TimeEntry { get; set; }
}
