using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

public class WorkSession
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;

    [Required]
    public DateTime EntryTime { get; set; }

    public DateTime? ExitTime { get; set; }

    public int? Duration { get; set; } // Durata in minuti

    [Required]
    public DateTime Date { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public bool IsOpen => ExitTime == null;

    [NotMapped]
    public string DurationFormatted
    {
        get
        {
            if (Duration == null) return "In corso";
            var hours = Duration.Value / 60;
            var minutes = Duration.Value % 60;
            return $"{hours}h {minutes}m";
        }
    }
}
