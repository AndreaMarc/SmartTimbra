using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Sistema notifiche per DPI
/// Gestisce alert scadenze, approvazioni richieste, alert magazzino
/// </summary>
public class PPENotification
{
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Tipo notifica: ExpiryWarning, RequestApproved, RequestRejected,
    /// RequestFulfilled, LowStock, RequestPending (per manager)
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Destinatario della notifica (null per notifiche broadcast a ruoli)
    /// </summary>
    public int? UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    /// <summary>
    /// Link opzionale all'articolo DPI coinvolto
    /// </summary>
    public int? PPEItemId { get; set; }

    [ForeignKey(nameof(PPEItemId))]
    public PPEItem? PPEItem { get; set; }

    /// <summary>
    /// Link opzionale all'assegnazione DPI coinvolta
    /// </summary>
    public int? PPEAssignmentId { get; set; }

    [ForeignKey(nameof(PPEAssignmentId))]
    public PPEAssignment? PPEAssignment { get; set; }

    /// <summary>
    /// Link opzionale alla richiesta DPI coinvolta
    /// </summary>
    public int? PPERequestId { get; set; }

    [ForeignKey(nameof(PPERequestId))]
    public PPERequest? PPERequest { get; set; }

    /// <summary>
    /// Messaggio della notifica
    /// </summary>
    [Required]
    [MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }

    /// <summary>
    /// Priorità: Low, Normal, High
    /// </summary>
    [MaxLength(20)]
    public string Priority { get; set; } = "Normal";
}
