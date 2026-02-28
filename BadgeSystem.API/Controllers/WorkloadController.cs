using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/workload")]
[Authorize(Roles = "Admin,Manager")]
public class WorkloadController : BaseApiController
{
    private readonly WorkloadAnalysisService _workloadService;

    public WorkloadController(WorkloadAnalysisService workloadService)
    {
        _workloadService = workloadService;
    }

    [HttpGet("alerts")]
    public async Task<ActionResult<List<WorkloadAlertDto>>> GetAllAlerts([FromQuery] bool includeAcknowledged = false)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _workloadService.GetAllAlertsAsync(includeAcknowledged));
    }

    [HttpGet("alerts/user/{userId}")]
    public async Task<ActionResult<List<WorkloadAlertDto>>> GetUserAlerts(int userId, [FromQuery] bool includeAcknowledged = false)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _workloadService.GetUserAlertsAsync(userId, includeAcknowledged));
    }

    [HttpPost("alerts/acknowledge")]
    public async Task<ActionResult<List<WorkloadAlertDto>>> AcknowledgeAlerts([FromBody] AcknowledgeAlertRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _workloadService.AcknowledgeAlertsAsync(request.AlertIds, CurrentUserId));
    }

    [HttpPost("analyze")]
    public async Task<ActionResult> AnalyzeWorkload([FromBody] AnalyzeWorkloadRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(async () =>
        {
            await _workloadService.AnalyzeWorkloadAsync(
                request.UserIds,
                request.DepartmentId,
                request.PeriodStart,
                request.PeriodEnd
            );
        });
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<WorkloadDashboardDto>> GetWorkloadDashboard([FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _workloadService.GetWorkloadDashboardAsync(departmentId));
    }

    [HttpGet("analysis/{year}/{month}")]
    public async Task<ActionResult<MonthlyWorkloadAnalysisDto>> GetMonthlyWorkloadAnalysis(int year, int month, [FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _workloadService.GetMonthlyWorkloadAnalysisAsync(year, month, departmentId));
    }
}
