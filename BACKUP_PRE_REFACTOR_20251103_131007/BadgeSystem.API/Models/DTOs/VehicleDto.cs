namespace BadgeSystem.API.Models.DTOs;

public class VehicleDto
{
    public int Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }
    public string? Color { get; set; }
    public int? CurrentSiteId { get; set; }
    public string? CurrentSiteName { get; set; }
    public string Status { get; set; } = string.Empty;
    public int Mileage { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public DateTime? TaxExpiryDate { get; set; }
    public DateTime? InspectionExpiryDate { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }
    public VehicleAssignmentDto? CurrentAssignment { get; set; }
}

public class VehicleAssignmentDto
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public string? VehicleLicensePlate { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string? Purpose { get; set; }
    public int? StartingMileage { get; set; }
    public int? EndingMileage { get; set; }
    public int? TotalMileage { get; set; }
    public string? Notes { get; set; }
}

public class CreateVehicleRequest
{
    public string LicensePlate { get; set; } = string.Empty;
    public string VehicleType { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }
    public string? Color { get; set; }
    public int? CurrentSiteId { get; set; }
    public int Mileage { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public DateTime? TaxExpiryDate { get; set; }
    public DateTime? InspectionExpiryDate { get; set; }
    public string? Notes { get; set; }
}

public class UpdateVehicleRequest
{
    public string? LicensePlate { get; set; }
    public string? VehicleType { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public int? Year { get; set; }
    public string? Color { get; set; }
    public int? CurrentSiteId { get; set; }
    public string? Status { get; set; }
    public int? Mileage { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public DateTime? NextMaintenanceDate { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public DateTime? TaxExpiryDate { get; set; }
    public DateTime? InspectionExpiryDate { get; set; }
    public string? Notes { get; set; }
    public bool? IsActive { get; set; }
}

public class AssignVehicleRequest
{
    public int UserId { get; set; }
    public string? Purpose { get; set; }
    public int? StartingMileage { get; set; }
}

public class ReturnVehicleRequest
{
    public int? EndingMileage { get; set; }
    public string? Notes { get; set; }
}
