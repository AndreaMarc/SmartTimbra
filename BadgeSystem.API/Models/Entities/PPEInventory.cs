using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Gestione quantità magazzino DPI per tipo e taglia
/// Traccia disponibilità, quantità in ordine e assegnate
/// </summary>
public class PPEInventory
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int PPETypeId { get; set; }

    [ForeignKey(nameof(PPETypeId))]
    public PPEType PPEType { get; set; } = null!;

    /// <summary>
    /// Taglia specifica (opzionale, null per DPI senza taglia come elmetti)
    /// </summary>
    [MaxLength(50)]
    public string? Size { get; set; }

    /// <summary>
    /// Quantità disponibile in magazzino
    /// </summary>
    [Required]
    public int QuantityInStock { get; set; } = 0;

    /// <summary>
    /// Quantità ordinata ma non ancora ricevuta
    /// </summary>
    [Required]
    public int QuantityOnOrder { get; set; } = 0;

    /// <summary>
    /// Quantità attualmente assegnata ai dipendenti (calcolata)
    /// </summary>
    public int QuantityAssigned { get; set; } = 0;

    public DateTime? LastStockCheck { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(500)]
    public string? Notes { get; set; }
}
