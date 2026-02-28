using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/workload")]
[Authorize(Roles = "Admin,Manager")]
public class WorkloadController : ControllerBase
{
    private readonly WorkloadAnalysisService _workloadService;

    public WorkloadController(WorkloadAnalysisService workloadService)
    {
        _workloadService = workloadService;
    }

    [HttpGet("alerts")]
    public async Task<ActionResult<List<WorkloadAlertDto>>> GetAllAlerts([FromQuery] bool includeAcknowledged = false)
    {
        try
        {
            var alerts = await _workloadService.GetAllAlertsAsync(includeAcknowledged);
            return Ok(alerts);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving workload alerts", error = ex.Message });
        }
    }

    [HttpGet("alerts/user/{userId}")]
    public async Task<ActionResult<List<WorkloadAlertDto>>> GetUserAlerts(int userId, [FromQuery] bool includeAcknowledged = false)
    {
        try
        {
            var alerts = await _workloadService.GetUserAlertsAsync(userId, includeAcknowledged);
            return Ok(alerts);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving user workload alerts", error = ex.Message });
        }
    }

    [HttpPost("alerts/acknowledge")]
    public async Task<ActionResult<List<WorkloadAlertDto>>> AcknowledgeAlerts([FromBody] AcknowledgeAlertRequest request)
    {
        try
        {
            var acknowledgedById = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var alerts = await _workloadService.AcknowledgeAlertsAsync(request.AlertIds, acknowledgedById);
            return Ok(alerts);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error acknowledging alerts", error = ex.Message });
        }
    }

    [HttpPost("analyze")]
    public async Task<ActionResult> AnalyzeWorkload([FromBody] AnalyzeWorkloadRequest request)
    {
        try
        {
            await _workloadService.AnalyzeWorkloadAsync(
                request.UserIds,
                request.DepartmentId,
                request.PeriodStart,
                request.PeriodEnd
            );

            return Ok(new { message = "Workload analysis completed successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error analyzing workload", error = ex.Message });
        }
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<WorkloadDashboardDto>> GetWorkloadDashboard([FromQuery] int? departmentId = null)
    {
        try
        {
            var dashboard = await _workloadService.GetWorkloadDashboardAsync(departmentId);
            return Ok(dashboard);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving workload dashboard", error = ex.Message });
        }
    }
}
