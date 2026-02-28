using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/vehicles")]
[Authorize]
public class VehiclesController : ControllerBase
{
    private readonly VehicleService _vehicleService;

    public VehiclesController(VehicleService vehicleService)
    {
        _vehicleService = vehicleService;
    }

    [HttpGet]
    public async Task<ActionResult<List<VehicleDto>>> GetAllVehicles([FromQuery] bool includeInactive = false)
    {
        try
        {
            var vehicles = await _vehicleService.GetAllVehiclesAsync(includeInactive);
            return Ok(vehicles);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving vehicles", error = ex.Message });
        }
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<VehicleDto>>> GetAvailableVehicles()
    {
        try
        {
            var vehicles = await _vehicleService.GetAvailableVehiclesAsync();
            return Ok(vehicles);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving available vehicles", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VehicleDto>> GetVehicleById(int id)
    {
        try
        {
            var vehicle = await _vehicleService.GetVehicleByIdAsync(id);
            if (vehicle == null)
                return NotFound(new { message = "Vehicle not found" });

            return Ok(vehicle);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving vehicle", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VehicleDto>> CreateVehicle([FromBody] CreateVehicleRequest request)
    {
        try
        {
            var vehicle = await _vehicleService.CreateVehicleAsync(request);
            return CreatedAtAction(nameof(GetVehicleById), new { id = vehicle.Id }, vehicle);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error creating vehicle", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VehicleDto>> UpdateVehicle(int id, [FromBody] UpdateVehicleRequest request)
    {
        try
        {
            var vehicle = await _vehicleService.UpdateVehicleAsync(id, request);
            return Ok(vehicle);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error updating vehicle", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteVehicle(int id)
    {
        try
        {
            var result = await _vehicleService.DeleteVehicleAsync(id);
            if (!result)
                return NotFound(new { message = "Vehicle not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error deleting vehicle", error = ex.Message });
        }
    }

    [HttpGet("{id}/history")]
    public async Task<ActionResult<List<VehicleAssignmentDto>>> GetVehicleHistory(int id)
    {
        try
        {
            var history = await _vehicleService.GetVehicleHistoryAsync(id);
            return Ok(history);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving vehicle history", error = ex.Message });
        }
    }

    [HttpPost("{id}/assign")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<VehicleAssignmentDto>> AssignVehicle(int id, [FromBody] AssignVehicleRequest request)
    {
        try
        {
            var assignment = await _vehicleService.AssignVehicleAsync(id, request);
            return Ok(assignment);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error assigning vehicle", error = ex.Message });
        }
    }

    [HttpPost("{id}/return")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<VehicleAssignmentDto>> ReturnVehicle(int id, [FromBody] ReturnVehicleRequest request)
    {
        try
        {
            var assignment = await _vehicleService.ReturnVehicleAsync(id, request);
            return Ok(assignment);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error returning vehicle", error = ex.Message });
        }
    }

    [HttpPut("{id}/maintenance")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<VehicleDto>> SetMaintenance(
        int id,
        [FromQuery] DateTime? lastMaintenanceDate,
        [FromQuery] DateTime? nextMaintenanceDate)
    {
        try
        {
            var vehicle = await _vehicleService.SetMaintenanceAsync(id, lastMaintenanceDate, nextMaintenanceDate);
            return Ok(vehicle);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error setting vehicle maintenance", error = ex.Message });
        }
    }

    [HttpGet("user/{userId}/history")]
    public async Task<ActionResult<List<VehicleAssignmentDto>>> GetUserVehicleHistory(int userId)
    {
        try
        {
            // Check authorization: Admin, Manager, or self
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            if (userRole != "Admin" && userRole != "Manager" && currentUserId != userId)
            {
                return Forbid();
            }

            var history = await _vehicleService.GetUserVehicleHistoryAsync(userId);
            return Ok(history);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving user vehicle history", error = ex.Message });
        }
    }
}
