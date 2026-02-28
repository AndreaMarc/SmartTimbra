using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/overtime")]
[Authorize]
public class OvertimeController : ControllerBase
{
    private readonly OvertimeCalculationService _overtimeService;

    public OvertimeController(OvertimeCalculationService overtimeService)
    {
        _overtimeService = overtimeService;
    }

    [HttpPost("calculate")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<OvertimeRecordDto>> CalculateOvertime([FromBody] CalculateOvertimeRequest request)
    {
        try
        {
            var record = await _overtimeService.CalculateOvertimeForDateAsync(request.UserId, request.Date);
            if (record == null)
                return NotFound(new { message = "No schedule found for user or HR module is disabled" });

            return Ok(record);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error calculating overtime", error = ex.Message });
        }
    }

    [HttpPost("calculate/batch")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> CalculateBatchOvertime([FromBody] CalculateOvertimeBatchRequest request)
    {
        try
        {
            var records = await _overtimeService.CalculateBatchOvertimeAsync(
                request.UserIds,
                request.DepartmentId,
                request.StartDate,
                request.EndDate
            );

            return Ok(records);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error calculating batch overtime", error = ex.Message });
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> GetUserOvertime(
        int userId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] bool? approvedOnly = null)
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

            var records = await _overtimeService.GetUserOvertimeRecordsAsync(userId, startDate, endDate, approvedOnly);
            return Ok(records);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving user overtime records", error = ex.Message });
        }
    }

    [HttpGet("department/{departmentId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> GetDepartmentOvertime(
        int departmentId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        try
        {
            var records = await _overtimeService.GetDepartmentOvertimeRecordsAsync(departmentId, startDate, endDate);
            return Ok(records);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving department overtime records", error = ex.Message });
        }
    }

    [HttpGet("pending-approval")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> GetPendingApprovals([FromQuery] int? departmentId = null)
    {
        try
        {
            var records = await _overtimeService.GetPendingApprovalsAsync(departmentId);
            return Ok(records);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving pending overtime approvals", error = ex.Message });
        }
    }

    [HttpPost("approve")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> ApproveOvertime([FromBody] ApproveOvertimeRequest request)
    {
        try
        {
            var approvedById = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var records = await _overtimeService.ApproveOvertimeAsync(request.OvertimeRecordIds, approvedById, request.Notes);
            return Ok(records);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error approving overtime", error = ex.Message });
        }
    }

    [HttpGet("summary")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<OvertimeSummaryDto>>> GetOvertimeSummary(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int? departmentId = null)
    {
        try
        {
            var summary = await _overtimeService.GetOvertimeSummaryAsync(startDate, endDate, departmentId);
            return Ok(summary);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving overtime summary", error = ex.Message });
        }
    }
}
