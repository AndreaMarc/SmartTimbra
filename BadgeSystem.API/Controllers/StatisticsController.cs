using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/statistics")]
[Authorize(Roles = "Admin,Manager")]
public class StatisticsController : BaseApiController
{
    private readonly StatisticsService _statisticsService;
    private readonly OvertimeCalculationService _overtimeService;

    public StatisticsController(
        StatisticsService statisticsService,
        OvertimeCalculationService overtimeService)
    {
        _statisticsService = statisticsService;
        _overtimeService = overtimeService;
    }

    [HttpGet("dashboard")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<object>> GetDashboardStats()
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _statisticsService.GetDashboardStatsAsync());
    }

    [HttpGet("department/{departmentId}")]
    public async Task<ActionResult<object>> GetDepartmentStats(int departmentId)
    {
        EnsureCanAccessDepartment(departmentId);
        return await ExecuteAsync(() => _statisticsService.GetDepartmentStatsAsync(departmentId));
    }

    [HttpGet("present")]
    public async Task<IActionResult> GetPresentEmployees([FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        if (IsManager)
        {
            if (departmentId.HasValue)
                EnsureCanAccessDepartment(departmentId.Value);
            departmentId = CurrentUser.DepartmentId;
        }
        return await ExecuteAsync(() => _statisticsService.GetPresentEmployeesAsync(departmentId), true);
    }

    [HttpGet("absent")]
    public async Task<IActionResult> GetAbsentEmployees([FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        if (IsManager)
        {
            if (departmentId.HasValue)
                EnsureCanAccessDepartment(departmentId.Value);
            departmentId = CurrentUser.DepartmentId;
        }
        return await ExecuteAsync(() => _statisticsService.GetAbsentEmployeesAsync(departmentId), true);
    }

    [HttpGet("live-dashboard")]
    public async Task<ActionResult<object>> GetLiveDashboard([FromQuery] int? departmentId = null, [FromQuery] int? siteId = null)
    {
        EnsureIsAdminOrManager();
        if (IsManager)
        {
            if (departmentId.HasValue)
                EnsureCanAccessDepartment(departmentId.Value);
            departmentId = CurrentUser.DepartmentId;
        }
        return await ExecuteAsync(() => _statisticsService.GetLiveDashboardAsync(departmentId, siteId));
    }

    [HttpGet("recent-activity")]
    public async Task<IActionResult> GetRecentActivity([FromQuery] int limit = 20, [FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        if (IsManager)
        {
            if (departmentId.HasValue)
                EnsureCanAccessDepartment(departmentId.Value);
            departmentId = CurrentUser.DepartmentId;
        }
        return await ExecuteAsync(() => _statisticsService.GetRecentActivityAsync(limit, departmentId), true);
    }

    [HttpGet("alerts")]
    public async Task<ActionResult<object>> GetAlerts([FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        if (IsManager)
        {
            if (departmentId.HasValue)
                EnsureCanAccessDepartment(departmentId.Value);
            departmentId = CurrentUser.DepartmentId;
        }
        return await ExecuteAsync(() => _statisticsService.GetAlertsAsync(departmentId));
    }

    [HttpGet("overtime-summary")]
    public async Task<ActionResult<object>> GetOvertimeSummary([FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        if (IsManager)
        {
            if (departmentId.HasValue)
                EnsureCanAccessDepartment(departmentId.Value);
            departmentId = CurrentUser.DepartmentId;
        }
        return await ExecuteAsync(() => _statisticsService.GetOvertimeSummaryForDashboardAsync(departmentId));
    }

    [HttpPost("alerts/{id}/acknowledge")]
    public async Task<ActionResult> AcknowledgeAlert(int id)
    {
        EnsureIsAdminOrManager();
        var result = await _statisticsService.AcknowledgeAlertAsync(id, CurrentUserId);
        if (!result)
            return NotFound();
        return Ok();
    }
}
