using System.ComponentModel.DataAnnotations;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Tipo di DPI (Dispositivo di Protezione Individuale)
/// Es: Casco, Scarpe antinfortunistiche, Guanti, Occhiali, ecc.
/// </summary>
public class PPEType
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
    public string Category { get; set; } = string.Empty; // Head, Hands, Feet, Eyes, Ears, Respiratory, Body

    /// <summary>
    /// Durata media in mesi prima della sostituzione
    /// </summary>
    public int? AverageLifespanMonths { get; set; }

    /// <summary>
    /// Se true, questo DPI è obbligatorio per determinati ruoli/siti
    /// </summary>
    public bool IsMandatory { get; set; } = false;

    [MaxLength(50)]
    public string? CertificationStandard { get; set; } // Es: EN 397 (caschi), EN ISO 20345 (scarpe)

    /// <summary>
    /// Soglia minima di giacenza in magazzino
    /// Quando la quantità scende sotto questo livello, viene generato un alert
    /// </summary>
    public int? MinimumStockLevel { get; set; }

    /// <summary>
    /// Punto di riordino - quando raggiunto, suggerisce di effettuare un ordine
    /// </summary>
    public int? ReorderPoint { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual ICollection<PPEItem> Items { get; set; } = new List<PPEItem>();
    public virtual ICollection<PPEInventory> Inventory { get; set; } = new List<PPEInventory>();
    public virtual ICollection<UserSize> UserSizes { get; set; } = new List<UserSize>();
    public virtual ICollection<PPERequest> Requests { get; set; } = new List<PPERequest>();
}
