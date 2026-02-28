namespace BadgeSystem.API.Models.Entities;

public class Vehicle
{
    public int Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty; // "Car", "Van", "Truck", "Motorcycle"
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }
    public string? Color { get; set; }
    public int? CurrentSiteId { get; set; }
    public string Status { get; set; } = "available"; // "available", "in_use", "maintenance", "out_of_service"
    public int Mileage { get; set; } = 0;
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public DateTime? TaxExpiryDate { get; set; }
    public DateTime? InspectionExpiryDate { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Site? CurrentSite { get; set; }
    public ICollection<VehicleAssignment> VehicleAssignments { get; set; } = new List<VehicleAssignment>();
}
