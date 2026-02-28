using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class VehicleService
{
    private readonly ApplicationDbContext _context;

    public VehicleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<VehicleDto>> GetAllVehiclesAsync(bool includeInactive = false)
    {
        var query = _context.Vehicles
            .Include(v => v.CurrentSite)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(v => v.IsActive);

        var vehicles = await query
            .OrderBy(v => v.LicensePlate)
            .ToListAsync();

        var vehicleDtos = new List<VehicleDto>();

        foreach (var vehicle in vehicles)
        {
            var currentAssignment = await GetCurrentAssignmentAsync(vehicle.Id);
            vehicleDtos.Add(MapToDto(vehicle, currentAssignment));
        }

        return vehicleDtos;
    }

    public async Task<List<VehicleDto>> GetAvailableVehiclesAsync()
    {
        var vehicles = await _context.Vehicles
            .Include(v => v.CurrentSite)
            .Where(v => v.IsActive && v.Status == "available")
            .OrderBy(v => v.LicensePlate)
            .ToListAsync();

        return vehicles.Select(v => MapToDto(v, null)).ToList();
    }

    public async Task<VehicleDto?> GetVehicleByIdAsync(int id)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.CurrentSite)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null)
            return null;

        var currentAssignment = await GetCurrentAssignmentAsync(id);
        return MapToDto(vehicle, currentAssignment);
    }

    public async Task<VehicleDto> CreateVehicleAsync(CreateVehicleRequest request)
    {
        // Validate unique license plate
        if (await _context.Vehicles.AnyAsync(v => v.LicensePlate == request.LicensePlate))
            throw new Exception($"Vehicle with license plate '{request.LicensePlate}' already exists");

        // Validate site if provided
        if (request.CurrentSiteId.HasValue)
        {
            var site = await _context.Sites.FindAsync(request.CurrentSiteId.Value);
            if (site == null)
                throw new Exception("Site not found");
        }

        var vehicle = new Vehicle
        {
            LicensePlate = request.LicensePlate,
            VehicleType = request.VehicleType,
            Brand = request.Brand,
            Model = request.Model,
            Year = request.Year,
            Color = request.Color,
            CurrentSiteId = request.CurrentSiteId,
            Status = "available",
            Mileage = request.Mileage,
            LastMaintenanceDate = request.LastMaintenanceDate,
            NextMaintenanceDate = request.NextMaintenanceDate,
            InsuranceExpiryDate = request.InsuranceExpiryDate,
            TaxExpiryDate = request.TaxExpiryDate,
            InspectionExpiryDate = request.InspectionExpiryDate,
            Notes = request.Notes,
            IsActive = true
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return (await GetVehicleByIdAsync(vehicle.Id))!;
    }

    public async Task<VehicleDto> UpdateVehicleAsync(int id, UpdateVehicleRequest request)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
            throw new Exception("Vehicle not found");

        // Validate unique license plate if changed
        if (!string.IsNullOrEmpty(request.LicensePlate) && request.LicensePlate != vehicle.LicensePlate)
        {
            if (await _context.Vehicles.AnyAsync(v => v.LicensePlate == request.LicensePlate && v.Id != id))
                throw new Exception($"Vehicle with license plate '{request.LicensePlate}' already exists");
            vehicle.LicensePlate = request.LicensePlate;
        }

        if (!string.IsNullOrEmpty(request.VehicleType))
            vehicle.VehicleType = request.VehicleType;

        if (request.Brand != null)
            vehicle.Brand = request.Brand;

        if (request.Model != null)
            vehicle.Model = request.Model;

        if (request.Year.HasValue)
            vehicle.Year = request.Year;

        if (request.Color != null)
            vehicle.Color = request.Color;

        if (request.CurrentSiteId.HasValue)
        {
            var site = await _context.Sites.FindAsync(request.CurrentSiteId.Value);
            if (site == null)
                throw new Exception("Site not found");
            vehicle.CurrentSiteId = request.CurrentSiteId;
        }

        if (!string.IsNullOrEmpty(request.Status))
            vehicle.Status = request.Status;

        if (request.Mileage.HasValue)
            vehicle.Mileage = request.Mileage.Value;

        if (request.LastMaintenanceDate.HasValue)
            vehicle.LastMaintenanceDate = request.LastMaintenanceDate;

        if (request.NextMaintenanceDate.HasValue)
            vehicle.NextMaintenanceDate = request.NextMaintenanceDate;

        if (request.InsuranceExpiryDate.HasValue)
            vehicle.InsuranceExpiryDate = request.InsuranceExpiryDate;

        if (request.TaxExpiryDate.HasValue)
            vehicle.TaxExpiryDate = request.TaxExpiryDate;

        if (request.InspectionExpiryDate.HasValue)
            vehicle.InspectionExpiryDate = request.InspectionExpiryDate;

        if (request.Notes != null)
            vehicle.Notes = request.Notes;

        if (request.IsActive.HasValue)
            vehicle.IsActive = request.IsActive.Value;

        await _context.SaveChangesAsync();

        return (await GetVehicleByIdAsync(id))!;
    }

    public async Task<bool> DeleteVehicleAsync(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null)
            return false;

        // Check if vehicle is currently assigned
        var hasActiveAssignment = await _context.VehicleAssignments
            .AnyAsync(va => va.VehicleId == id && va.ReturnedAt == null);

        if (hasActiveAssignment)
            throw new Exception("Cannot delete vehicle that is currently assigned. Return the vehicle first.");

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<VehicleAssignmentDto>> GetVehicleHistoryAsync(int vehicleId)
    {
        var assignments = await _context.VehicleAssignments
            .Include(va => va.User)
            .Include(va => va.Vehicle)
            .Where(va => va.VehicleId == vehicleId)
            .OrderByDescending(va => va.AssignedAt)
            .ToListAsync();

        return assignments.Select(MapAssignmentToDto).ToList();
    }

    public async Task<List<VehicleAssignmentDto>> GetUserVehicleHistoryAsync(int userId)
    {
        var assignments = await _context.VehicleAssignments
            .Include(va => va.User)
            .Include(va => va.Vehicle)
            .Where(va => va.UserId == userId)
            .OrderByDescending(va => va.AssignedAt)
            .ToListAsync();

        return assignments.Select(MapAssignmentToDto).ToList();
    }

    public async Task<VehicleAssignmentDto> AssignVehicleAsync(int vehicleId, AssignVehicleRequest request)
    {
        var vehicle = await _context.Vehicles.FindAsync(vehicleId);
        if (vehicle == null)
            throw new Exception("Vehicle not found");

        if (!vehicle.IsActive)
            throw new Exception("Cannot assign inactive vehicle");

        if (vehicle.Status != "available")
            throw new Exception($"Vehicle is not available. Current status: {vehicle.Status}");

        var user = await _context.Users.FindAsync(request.UserId);
        if (user == null)
            throw new Exception("User not found");

        // Check if vehicle is already assigned
        var existingAssignment = await _context.VehicleAssignments
            .FirstOrDefaultAsync(va => va.VehicleId == vehicleId && va.ReturnedAt == null);

        if (existingAssignment != null)
            throw new Exception("Vehicle is already assigned");

        var assignment = new VehicleAssignment
        {
            VehicleId = vehicleId,
            UserId = request.UserId,
            AssignedAt = DateTime.UtcNow,
            Purpose = request.Purpose,
            StartingMileage = request.StartingMileage ?? vehicle.Mileage
        };

        _context.VehicleAssignments.Add(assignment);

        // Update vehicle status
        vehicle.Status = "in_use";

        await _context.SaveChangesAsync();

        // Reload with includes
        var created = await _context.VehicleAssignments
            .Include(va => va.User)
            .Include(va => va.Vehicle)
            .FirstAsync(va => va.Id == assignment.Id);

        return MapAssignmentToDto(created);
    }

    public async Task<VehicleAssignmentDto> ReturnVehicleAsync(int vehicleId, ReturnVehicleRequest request)
    {
        var assignment = await _context.VehicleAssignments
            .Include(va => va.User)
            .Include(va => va.Vehicle)
            .FirstOrDefaultAsync(va => va.VehicleId == vehicleId && va.ReturnedAt == null);

        if (assignment == null)
            throw new Exception("No active assignment found for this vehicle");

        var vehicle = await _context.Vehicles.FindAsync(vehicleId);
        if (vehicle == null)
            throw new Exception("Vehicle not found");

        assignment.ReturnedAt = DateTime.UtcNow;
        assignment.EndingMileage = request.EndingMileage ?? vehicle.Mileage;

        if (!string.IsNullOrEmpty(request.Notes))
            assignment.Notes = request.Notes;

        // Update vehicle
        vehicle.Status = "available";
        if (request.EndingMileage.HasValue)
            vehicle.Mileage = request.EndingMileage.Value;

        await _context.SaveChangesAsync();

        return MapAssignmentToDto(assignment);
    }

    public async Task<VehicleDto> SetMaintenanceAsync(int vehicleId, DateTime? lastMaintenanceDate, DateTime? nextMaintenanceDate)
    {
        var vehicle = await _context.Vehicles.FindAsync(vehicleId);
        if (vehicle == null)
            throw new Exception("Vehicle not found");

        if (lastMaintenanceDate.HasValue)
            vehicle.LastMaintenanceDate = lastMaintenanceDate;

        if (nextMaintenanceDate.HasValue)
            vehicle.NextMaintenanceDate = nextMaintenanceDate;

        vehicle.Status = "maintenance";

        await _context.SaveChangesAsync();

        return (await GetVehicleByIdAsync(vehicleId))!;
    }

    private async Task<VehicleAssignmentDto?> GetCurrentAssignmentAsync(int vehicleId)
    {
        var assignment = await _context.VehicleAssignments
            .Include(va => va.User)
            .Include(va => va.Vehicle)
            .FirstOrDefaultAsync(va => va.VehicleId == vehicleId && va.ReturnedAt == null);

        return assignment != null ? MapAssignmentToDto(assignment) : null;
    }

    private VehicleDto MapToDto(Vehicle vehicle, VehicleAssignmentDto? currentAssignment)
    {
        return new VehicleDto
        {
            Id = vehicle.Id,
            LicensePlate = vehicle.LicensePlate,
            VehicleType = vehicle.VehicleType,
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            Year = vehicle.Year,
            Color = vehicle.Color,
            CurrentSiteId = vehicle.CurrentSiteId,
            CurrentSiteName = vehicle.CurrentSite?.Name,
            Status = vehicle.Status,
            Mileage = vehicle.Mileage,
            LastMaintenanceDate = vehicle.LastMaintenanceDate,
            NextMaintenanceDate = vehicle.NextMaintenanceDate,
            InsuranceExpiryDate = vehicle.InsuranceExpiryDate,
            TaxExpiryDate = vehicle.TaxExpiryDate,
            InspectionExpiryDate = vehicle.InspectionExpiryDate,
            Notes = vehicle.Notes,
            IsActive = vehicle.IsActive,
            CurrentAssignment = currentAssignment
        };
    }

    private VehicleAssignmentDto MapAssignmentToDto(VehicleAssignment assignment)
    {
        int? totalMileage = null;
        if (assignment.StartingMileage.HasValue && assignment.EndingMileage.HasValue)
        {
            totalMileage = assignment.EndingMileage.Value - assignment.StartingMileage.Value;
        }

        return new VehicleAssignmentDto
        {
            Id = assignment.Id,
            VehicleId = assignment.VehicleId,
            VehicleLicensePlate = assignment.Vehicle.LicensePlate,
            UserId = assignment.UserId,
            UserFullName = assignment.User.FullName,
            AssignedAt = assignment.AssignedAt,
            ReturnedAt = assignment.ReturnedAt,
            Purpose = assignment.Purpose,
            StartingMileage = assignment.StartingMileage,
            EndingMileage = assignment.EndingMileage,
            TotalMileage = totalMileage,
            Notes = assignment.Notes
        };
    }
}
