using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/work-schedules")]
public class WorkSchedulesController : BaseApiController
{
    private readonly WorkScheduleService _scheduleService;

    public WorkSchedulesController(WorkScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<WorkScheduleDto>>> GetAllSchedules()
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _scheduleService.GetAllSchedulesAsync());
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<WorkScheduleDto>>> GetSchedulesByUser(int userId)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(() => _scheduleService.GetSchedulesByUserAsync(userId));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkScheduleDto>> GetScheduleById(int id)
    {
        var schedule = await _scheduleService.GetScheduleByIdAsync(id);
        if (schedule == null)
            return NotFound(new { message = "Schedule not found" });

        EnsureCanAccessUser(schedule.UserId);
        return Ok(schedule);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> CreateSchedule([FromBody] CreateWorkScheduleRequest request)
    {
        EnsureIsAdminOrManager();
        var schedule = await _scheduleService.CreateScheduleAsync(request);
        return CreatedAtAction(nameof(GetScheduleById), new { id = schedule.Id }, schedule);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<WorkScheduleDto>> UpdateSchedule(int id, [FromBody] UpdateWorkScheduleRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _scheduleService.UpdateScheduleAsync(id, request));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteSchedule(int id)
    {
        EnsureIsAdmin();
        var result = await _scheduleService.DeleteScheduleAsync(id);
        if (!result)
            return NotFound(new { message = "Schedule not found" });
        return NoContent();
    }

    [HttpPost("{id}/activate")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> ActivateSchedule(int id)
    {
        EnsureIsAdminOrManager();
        var result = await _scheduleService.ActivateScheduleAsync(id);
        if (!result)
            return NotFound(new { message = "Schedule not found" });
        return Ok(new { message = "Schedule activated successfully" });
    }

    [HttpGet("{id}/rules")]
    public async Task<ActionResult<List<WorkScheduleRuleDto>>> GetScheduleRules(int id)
    {
        return await ExecuteAsync(() => _scheduleService.GetScheduleRulesAsync(id));
    }

    [HttpPost("{id}/rules")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<WorkScheduleRuleDto>> AddRule(int id, [FromBody] CreateWorkScheduleRuleRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _scheduleService.AddRuleAsync(id, request));
    }

    [HttpPut("rules/{ruleId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<WorkScheduleRuleDto>> UpdateRule(int ruleId, [FromBody] CreateWorkScheduleRuleRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _scheduleService.UpdateRuleAsync(ruleId, request));
    }

    [HttpDelete("rules/{ruleId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> DeleteRule(int ruleId)
    {
        EnsureIsAdminOrManager();
        var result = await _scheduleService.DeleteRuleAsync(ruleId);
        if (!result)
            return NotFound(new { message = "Rule not found" });
        return NoContent();
    }
}
