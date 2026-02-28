using System.ComponentModel.DataAnnotations;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Tipo di certificazione/abilitazione
/// Es: Patentino muletto, Corso sicurezza, Visita medica, Abilitazione elettrica, ecc.
/// </summary>
public class CertificationType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty; // Safety, Professional, Medical, Legal, Technical

    /// <summary>
    /// Se true, la certificazione ha una scadenza e deve essere rinnovata
    /// </summary>
    public bool RequiresRenewal { get; set; } = true;

    /// <summary>
    /// Validità in mesi della certificazione
    /// </summary>
    public int? ValidityMonths { get; set; }

    /// <summary>
    /// Giorni prima della scadenza per iniziare gli alert
    /// </summary>
    public int AlertDaysBeforeExpiry { get; set; } = 30;

    /// <summary>
    /// Se true, è obbligatoria per determinati ruoli
    /// </summary>
    public bool IsMandatory { get; set; } = false;

    /// <summary>
    /// Ente certificatore (opzionale)
    /// </summary>
    [MaxLength(200)]
    public string? IssuingAuthority { get; set; }

    /// <summary>
    /// Se true, richiede upload del documento
    /// </summary>
    public bool RequiresDocument { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<EmployeeCertification> EmployeeCertifications { get; set; } = new List<EmployeeCertification>();
}
