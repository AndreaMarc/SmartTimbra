namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Leave Type - Tipologia di assenza (Ferie, Permesso, Malattia, ROL, ecc.)
/// </summary>
public class LeaveType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty; // Ferie, Permesso, Malattia, ROL, Ex-festività

    public string? Description { get; set; }

    public string Color { get; set; } = "#3b82f6"; // Colore per calendario

    public bool RequiresApproval { get; set; } = true; // Richiede approvazione manager

    public bool IsPaid { get; set; } = true; // È retribuito

    public bool CountsTowardsBalance { get; set; } = true; // Scala dal monte ore/giorni

    public bool RequiresAttachment { get; set; } = false; // Richiede allegato (es. certificato medico)

    public int? MaxDaysPerRequest { get; set; } // Massimo giorni per richiesta

    public int? MinDaysAdvanceNotice { get; set; } // Preavviso minimo in giorni

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
}
