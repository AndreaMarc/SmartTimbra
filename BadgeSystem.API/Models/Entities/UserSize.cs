using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Taglie personali del dipendente per ogni tipo di DPI
/// Raccolte al primo accesso o aggiornate nel tempo
/// </summary>
public class UserSize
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
    /// Taglia per questo tipo di DPI (es: 42, M, L, XL)
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string Size { get; set; } = string.Empty;

    [Required]
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}
