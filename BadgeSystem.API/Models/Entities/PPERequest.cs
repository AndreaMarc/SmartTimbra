using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Richiesta di materiale DPI da parte di un dipendente
/// Include sistema ticket, approvazione manager e tracciamento stato
/// </summary>
public class PPERequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [Required]
    public int PPETypeId { get; set; }

    [ForeignKey(nameof(PPETypeId))]
    public PPEType PPEType { get; set; } = null!;

    /// <summary>
    /// Taglia richiesta (opzionale, dipende dal tipo DPI)
    /// </summary>
    [MaxLength(50)]
    public string? Size { get; set; }

    /// <summary>
    /// Motivo della richiesta (es: sostituzione, primo utilizzo, smarrito, danneggiato)
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    /// <summary>
    /// Stati: Pending (in attesa), Approved (approvata), Rejected (rifiutata), Fulfilled (evasa)
    /// </summary>
    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Pending";

    /// <summary>
    /// Numero ticket univoco auto-generato (formato: PPE-YYYYMMDD-XXXXX)
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string TicketNumber { get; set; } = string.Empty;

    [Required]
    public DateTime RequestDate { get; set; } = DateTime.UtcNow;

    public DateTime? ApprovedDate { get; set; }

    public int? ApprovedByUserId { get; set; }

    [ForeignKey(nameof(ApprovedByUserId))]
    public User? ApprovedBy { get; set; }

    [MaxLength(500)]
    public string? RejectionReason { get; set; }

    /// <summary>
    /// Link all'assegnazione creata quando la richiesta viene evasa
    /// </summary>
    public int? FulfilledByAssignmentId { get; set; }

    [ForeignKey(nameof(FulfilledByAssignmentId))]
    public PPEAssignment? FulfilledByAssignment { get; set; }

    public DateTime? FulfilledDate { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
