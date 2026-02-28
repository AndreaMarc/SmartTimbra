using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Certificazione posseduta da un dipendente
/// Traccia rilascio, scadenza, rinnovi e documenti
/// </summary>
public class EmployeeCertification
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [Required]
    public int CertificationTypeId { get; set; }

    [ForeignKey(nameof(CertificationTypeId))]
    public CertificationType CertificationType { get; set; } = null!;

    /// <summary>
    /// Numero/codice del certificato
    /// </summary>
    [MaxLength(100)]
    public string? CertificateNumber { get; set; }

    [Required]
    public DateTime IssueDate { get; set; }

    /// <summary>
    /// Data di scadenza della certificazione
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Valid"; // Valid, Expired, Suspended, Revoked, PendingRenewal

    /// <summary>
    /// Ente che ha rilasciato la certificazione
    /// </summary>
    [MaxLength(200)]
    public string? IssuedBy { get; set; }

    /// <summary>
    /// DEPRECATED: Use Documents navigation property instead
    /// Path del documento caricato (PDF, immagine, ecc.)
    /// </summary>
    [MaxLength(500)]
    [Obsolete("Use Documents navigation property for new documents")]
    public string? DocumentPath { get; set; }

    /// <summary>
    /// DEPRECATED: Use Documents navigation property instead
    /// Nome originale del file caricato
    /// </summary>
    [MaxLength(200)]
    [Obsolete("Use Documents navigation property for new documents")]
    public string? DocumentFileName { get; set; }

    /// <summary>
    /// DEPRECATED: Use Documents navigation property instead
    /// Tipo MIME del documento
    /// </summary>
    [MaxLength(100)]
    [Obsolete("Use Documents navigation property for new documents")]
    public string? DocumentMimeType { get; set; }

    /// <summary>
    /// DEPRECATED: Use Documents navigation property instead
    /// Dimensione del file in bytes
    /// </summary>
    [Obsolete("Use Documents navigation property for new documents")]
    public long? DocumentSize { get; set; }

    /// <summary>
    /// NEW: Documents linked to this certification (certificates, supporting docs, etc.)
    /// Use this for all new document uploads instead of DocumentPath fields
    /// </summary>
    public virtual ICollection<EmployeeDocument> Documents { get; set; } = new List<EmployeeDocument>();

    /// <summary>
    /// Voto o risultato ottenuto (opzionale)
    /// </summary>
    [MaxLength(50)]
    public string? Grade { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    /// <summary>
    /// Se true, invia reminder per il rinnovo
    /// </summary>
    public bool SendRenewalReminder { get; set; } = true;

    /// <summary>
    /// ID della certificazione precedente (in caso di rinnovo)
    /// </summary>
    public int? RenewedFromId { get; set; }

    [ForeignKey(nameof(RenewedFromId))]
    public EmployeeCertification? RenewedFrom { get; set; }

    /// <summary>
    /// Certificazioni che rinnovano questa
    /// </summary>
    public virtual ICollection<EmployeeCertification> Renewals { get; set; } = new List<EmployeeCertification>();

    public int? CreatedById { get; set; }

    [ForeignKey(nameof(CreatedById))]
    public User? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
