namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Leave Request - Richiesta di assenza (ferie, permesso, malattia, ecc.)
/// </summary>
public class LeaveRequest
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int LeaveTypeId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal TotalDays { get; set; } // Giorni lavorativi (esclude weekend e festivi)

    public decimal TotalHours { get; set; } // Per permessi orari

    public bool IsHalfDay { get; set; } = false; // Mezza giornata

    public string? HalfDayPeriod { get; set; } // "Morning" o "Afternoon"

    public string Reason { get; set; } = string.Empty; // Motivazione dipendente

    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Cancelled

    public int? ApprovedByUserId { get; set; }

    public DateTime? ApprovedDate { get; set; }

    public string? ManagerNotes { get; set; } // Note del manager

    public string? RejectionReason { get; set; } // Motivo rifiuto

    // Attachment per certificati medici, ecc.
    public string? AttachmentPath { get; set; }

    public string? AttachmentFileName { get; set; }

    public DateTime RequestDate { get; set; } = DateTime.UtcNow; // Data richiesta

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual LeaveType LeaveType { get; set; } = null!;
    public virtual User? ApprovedByUser { get; set; }
}
