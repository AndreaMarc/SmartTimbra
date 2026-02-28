using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Assegnazione di un DPI a un dipendente
/// Traccia consegna, riconsegna e sostituzioni
/// </summary>
public class PPEAssignment
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PPEItemId { get; set; }

    [ForeignKey(nameof(PPEItemId))]
    public PPEItem PPEItem { get; set; } = null!;

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [Required]
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data prevista di restituzione (opzionale)
    /// </summary>
    public DateTime? ExpectedReturnDate { get; set; }

    /// <summary>
    /// Data effettiva di restituzione
    /// </summary>
    public DateTime? ReturnedDate { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Active"; // Active, Returned, Replaced, Lost, Damaged

    /// <summary>
    /// Condizione al momento della consegna
    /// </summary>
    [MaxLength(20)]
    public string? ConditionAtIssue { get; set; } = "New"; // New, Good, Fair

    /// <summary>
    /// Condizione al momento della restituzione
    /// </summary>
    [MaxLength(20)]
    public string? ConditionAtReturn { get; set; }

    /// <summary>
    /// Firma digitale o conferma di avvenuta consegna
    /// </summary>
    public bool IsAcknowledged { get; set; } = false;

    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>
    /// ID dell'assegnazione di sostituzione (se questo DPI è stato sostituito)
    /// </summary>
    public int? ReplacedByAssignmentId { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public int? AssignedById { get; set; }

    [ForeignKey(nameof(AssignedById))]
    public User? AssignedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// NEW: Documents linked to this PPE assignment
    /// Examples: delivery receipt, acknowledgment signature, condition photos, safety certificates
    /// </summary>
    public virtual ICollection<EmployeeDocument> Documents { get; set; } = new List<EmployeeDocument>();
}
