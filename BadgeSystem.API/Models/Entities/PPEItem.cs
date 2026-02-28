using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Articolo DPI specifico nell'inventario
/// Rappresenta un singolo dispositivo fisico
/// </summary>
public class PPEItem
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PPETypeId { get; set; }

    [ForeignKey(nameof(PPETypeId))]
    public PPEType PPEType { get; set; } = null!;

    [Required]
    [MaxLength(50)]
    public string SerialNumber { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Size { get; set; } // XS, S, M, L, XL, numeric sizes, etc.

    [MaxLength(100)]
    public string? Brand { get; set; }

    [MaxLength(100)]
    public string? Model { get; set; }

    public DateTime PurchaseDate { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal? PurchaseCost { get; set; }

    /// <summary>
    /// Data di scadenza/fine vita prevista del DPI
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "InStock"; // InStock, Assigned, InUse, Damaged, Retired

    [MaxLength(500)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<PPEAssignment> Assignments { get; set; } = new List<PPEAssignment>();
}
