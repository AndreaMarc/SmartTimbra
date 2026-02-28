namespace BadgeSystem.API.Models.Entities;

public class VehicleAssignment
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int UserId { get; set; }
    public DateTime AssignedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string? Purpose { get; set; }
    public int? StartingMileage { get; set; }
    public int? EndingMileage { get; set; }
    public string? Notes { get; set; }

    // Navigation properties
    public Vehicle Vehicle { get; set; } = null!;
    public User User { get; set; } = null!;
}
