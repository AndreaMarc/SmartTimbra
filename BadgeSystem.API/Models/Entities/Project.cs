namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Project - Progetto/Commessa aziendale
/// </summary>
public class Project
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty; // Codice commessa univoco

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ClientName { get; set; }

    public string? ClientContact { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    public string Status { get; set; } = "Active"; // Active, OnHold, Completed, Cancelled

    public decimal? BudgetHours { get; set; } // Ore previste

    public decimal? BudgetAmount { get; set; } // Budget economico

    public decimal ActualHours { get; set; } = 0; // Ore effettive registrate

    public decimal ActualCost { get; set; } = 0; // Costo effettivo

    public int? ProjectManagerId { get; set; } // Responsabile progetto

    public bool IsBillable { get; set; } = true; // Fatturabile al cliente

    public decimal? HourlyRate { get; set; } // Tariffa oraria standard progetto

    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual User? ProjectManager { get; set; }
    public virtual ICollection<ProjectAssignment> Assignments { get; set; } = new List<ProjectAssignment>();
    public virtual ICollection<ProjectTimeEntry> TimeEntries { get; set; } = new List<ProjectTimeEntry>();
    public virtual ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
}
