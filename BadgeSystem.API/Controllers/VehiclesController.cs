using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/vehicles")]
public class VehiclesController : BaseApiController
{
    private readonly VehicleService _vehicleService;

    public VehiclesController(VehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    /// <summary>
    /// Gets all vehicles with optional filter for inactive vehicles
    /// </summary>
    /// <param name="includeInactive">Include inactive vehicles in results</param>
    /// <returns>List of vehicles</returns>
    [HttpGet]
    public async Task<ActionResult<List<VehicleDto>>> GetAllVehicles([FromQuery] bool includeInactive = false)
    {
        return await ExecuteAsync(() => _vehicleService.GetAllVehiclesAsync(includeInactive));
    }

    /// <summary>
    /// Gets all available vehicles (not currently assigned)
    /// </summary>
    /// <returns>List of available vehicles</returns>
    [HttpGet("available")]
    public async Task<ActionResult<List<VehicleDto>>> GetAvailableVehicles()
    {
        return await ExecuteAsync(() => _vehicleService.GetAvailableVehiclesAsync());
    }

    /// <summary>
    /// Gets a specific vehicle by ID
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <returns>Vehicle details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<VehicleDto>> GetVehicleById(int id)
    {
        return await ExecuteAsync(async () =>
        {
            var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
            return vehicle ?? throw new KeyNotFoundException($"Vehicle with ID {id} not found");
        });
    }

    /// <summary>
    /// Creates a new vehicle (Admin only)
    /// </summary>
    /// <param name="request">Vehicle creation data</param>
    /// <returns>Created vehicle</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateVehicle([FromBody] CreateVehicleRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var vehicle = await _vehicleService.CreateVehicleAsync(request);
            return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.Id }, vehicle);
        }, true);
    }

    /// <summary>
    /// Updates an existing vehicle (Admin only)
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <param name="request">Updated vehicle data</param>
    /// <returns>Updated vehicle</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VehicleDto>> UpdateVehicle(int id, [FromBody] UpdateVehicleRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _vehicleService.UpdateVehicleAsync(id, request));
    }

    /// <summary>
    /// Deletes a vehicle permanently (Admin only)
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteVehicle(int id)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var result = await _vehicleService.DeleteVehicleAsync(id);
            if (!result)
                throw new KeyNotFoundException($"Vehicle with ID {id} not found");
            return NoContent();
        }, true);
    }

    /// <summary>
    /// Gets assignment history for a specific vehicle
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <returns>List of vehicle assignments</returns>
    [HttpGet("{id}/history")]
    public async Task<ActionResult<List<VehicleAssignmentDto>>> GetVehicleHistory(int id)
    {
        return await ExecuteAsync(() => _vehicleService.GetVehicleHistoryAsync(id));
    }

    /// <summary>
    /// Assigns a vehicle to a user (Admin/Manager only)
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <param name="request">Assignment data with user ID and notes</param>
    /// <returns>Created vehicle assignment</returns>
    [HttpPost("{id}/assign")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<VehicleAssignmentDto>> AssignVehicle(int id, [FromBody] AssignVehicleRequest request)
    {
        EnsureIsAdminOrManager();
        // BUSINESS RULE: Vehicle must be available (not currently assigned)
        return await ExecuteAsync(() => _vehicleService.AssignVehicleAsync(id, request));
    }

    /// <summary>
    /// Returns a vehicle from a user (Admin/Manager only)
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <param name="request">Return data with optional return notes</param>
    /// <returns>Updated vehicle assignment</returns>
    [HttpPost("{id}/return")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<VehicleAssignmentDto>> ReturnVehicle(int id, [FromBody] ReturnVehicleRequest request)
    {
        EnsureIsAdminOrManager();
        // BUSINESS RULE: Vehicle must be currently assigned
        return await ExecuteAsync(() => _vehicleService.ReturnVehicleAsync(id, request));
    }

    /// <summary>
    /// Updates vehicle maintenance dates (Admin only)
    /// </summary>
    /// <param name="id">Vehicle ID</param>
    /// <param name="lastMaintenanceDate">Date of last maintenance</param>
    /// <param name="nextMaintenanceDate">Date of next scheduled maintenance</param>
    /// <returns>Updated vehicle</returns>
    [HttpPut("{id}/maintenance")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VehicleDto>> SetVehicleMaintenance(
        int id,
        [FromQuery] DateTime? lastMaintenanceDate,
        [FromQuery] DateTime? nextMaintenanceDate)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _vehicleService.SetMaintenanceAsync(id, lastMaintenanceDate, nextMaintenanceDate));
    }

    /// <summary>
    /// Gets vehicle assignment history for a specific user
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <returns>List of user's vehicle assignments</returns>
    [HttpGet("user/{userId}/history")]
    public async Task<ActionResult<List<VehicleAssignmentDto>>> GetUserVehicleHistory(int userId)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(() => _vehicleService.GetUserVehicleHistoryAsync(userId));
    }
}
