using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/overtime")]
[Authorize(Roles = "Admin,Manager")]
public class OvertimeController : BaseApiController
{
    private readonly OvertimeCalculationService _overtimeService;

    public OvertimeController(OvertimeCalculationService overtimeService)
    {
        _overtimeService = overtimeService;
    }

    [HttpPost("calculate")]
    public async Task<ActionResult<OvertimeRecordDto>> CalculateOvertime([FromBody] CalculateOvertimeRequest request)
    {
        EnsureIsAdminOrManager();
        var record = await _overtimeService.CalculateOvertimeForDateAsync(request.UserId, request.Date);
        if (record == null)
            return NotFound(new { message = "No schedule found for user or HR module is disabled" });
        return Ok(record);
    }

    [HttpPost("calculate/batch")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> CalculateBatchOvertime([FromBody] CalculateOvertimeBatchRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _overtimeService.CalculateBatchOvertimeAsync(
            request.UserIds,
            request.DepartmentId,
            request.StartDate,
            request.EndDate
        ));
    }

    [HttpGet("user/{userId}")]
    [AllowAnonymous]
    [Authorize]
    public async Task<ActionResult<List<OvertimeRecordDto>>> GetUserOvertime(
        int userId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] bool? approvedOnly = null)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(() => _overtimeService.GetUserOvertimeRecordsAsync(userId, startDate, endDate, approvedOnly));
    }

    [HttpGet("department/{departmentId}")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> GetDepartmentOvertime(
        int departmentId,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _overtimeService.GetDepartmentOvertimeRecordsAsync(departmentId, startDate, endDate));
    }

    [HttpGet("pending-approval")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> GetPendingApprovals([FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _overtimeService.GetPendingApprovalsAsync(departmentId));
    }

    [HttpPost("approve")]
    public async Task<ActionResult<List<OvertimeRecordDto>>> ApproveOvertime([FromBody] ApproveOvertimeRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _overtimeService.ApproveOvertimeAsync(request.OvertimeRecordIds, CurrentUserId, request.Notes));
    }

    [HttpGet("summary")]
    public async Task<ActionResult<List<OvertimeSummaryDto>>> GetOvertimeSummary(
        [FromQuery] DateTime startDate,
        [FromQuery] DateTime endDate,
        [FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _overtimeService.GetOvertimeSummaryAsync(startDate, endDate, departmentId));
    }
}
