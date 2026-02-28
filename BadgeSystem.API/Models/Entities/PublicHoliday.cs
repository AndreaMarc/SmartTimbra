namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Public Holiday - Festività nazionali/aziendali
/// </summary>
public class PublicHoliday
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty; // es. "Natale", "Ferragosto"

    public DateTime Date { get; set; }

    public int Year { get; set; }

    public bool IsRecurring { get; set; } = true; // Ricorre ogni anno

    public int? RecurringMonth { get; set; } // 1-12

    public int? RecurringDay { get; set; } // 1-31

    public bool IsNational { get; set; } = true; // Festività nazionale vs aziendale

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
