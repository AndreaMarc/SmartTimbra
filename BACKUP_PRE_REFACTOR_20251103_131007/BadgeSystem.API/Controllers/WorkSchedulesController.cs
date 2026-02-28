using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/workschedules")]
[Authorize]
public class WorkSchedulesController : ControllerBase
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
        try
        {
            var schedules = await _scheduleService.GetAllSchedulesAsync();
            return Ok(schedules);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving schedules", error = ex.Message });
        }
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<WorkScheduleDto>>> GetSchedulesByUser(int userId)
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

            var schedules = await _scheduleService.GetSchedulesByUserAsync(userId);
            return Ok(schedules);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving user schedules", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<WorkScheduleDto>> GetScheduleById(int id)
    {
        try
        {
            var schedule = await _scheduleService.GetScheduleByIdAsync(id);
            if (schedule == null)
                return NotFound(new { message = "Schedule not found" });

            // Check authorization
            var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
            var currentUserId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

            if (userRole != "Admin" && userRole != "Manager" && currentUserId != schedule.UserId)
            {
                return Forbid();
            }

            return Ok(schedule);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving schedule", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<WorkScheduleDto>> CreateSchedule([FromBody] CreateWorkScheduleRequest request)
    {
        try
        {
            var schedule = await _scheduleService.CreateScheduleAsync(request);
            return CreatedAtAction(nameof(GetScheduleById), new { id = schedule.Id }, schedule);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error creating schedule", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<WorkScheduleDto>> UpdateSchedule(int id, [FromBody] UpdateWorkScheduleRequest request)
    {
        try
        {
            var schedule = await _scheduleService.UpdateScheduleAsync(id, request);
            return Ok(schedule);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error updating schedule", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteSchedule(int id)
    {
        try
        {
            var result = await _scheduleService.DeleteScheduleAsync(id);
            if (!result)
                return NotFound(new { message = "Schedule not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error deleting schedule", error = ex.Message });
        }
    }

    [HttpPost("{id}/activate")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> ActivateSchedule(int id)
    {
        try
        {
            var result = await _scheduleService.ActivateScheduleAsync(id);
            if (!result)
                return NotFound(new { message = "Schedule not found" });

            return Ok(new { message = "Schedule activated successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error activating schedule", error = ex.Message });
        }
    }

    [HttpGet("{id}/rules")]
    public async Task<ActionResult<List<WorkScheduleRuleDto>>> GetScheduleRules(int id)
    {
        try
        {
            var rules = await _scheduleService.GetScheduleRulesAsync(id);
            return Ok(rules);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving schedule rules", error = ex.Message });
        }
    }

    [HttpPost("{id}/rules")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<WorkScheduleRuleDto>> AddRule(int id, [FromBody] CreateWorkScheduleRuleRequest request)
    {
        try
        {
            var rule = await _scheduleService.AddRuleAsync(id, request);
            return Ok(rule);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error adding rule", error = ex.Message });
        }
    }

    [HttpPut("rules/{ruleId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<WorkScheduleRuleDto>> UpdateRule(int ruleId, [FromBody] CreateWorkScheduleRuleRequest request)
    {
        try
        {
            var rule = await _scheduleService.UpdateRuleAsync(ruleId, request);
            return Ok(rule);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error updating rule", error = ex.Message });
        }
    }

    [HttpDelete("rules/{ruleId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> DeleteRule(int ruleId)
    {
        try
        {
            var result = await _scheduleService.DeleteRuleAsync(ruleId);
            if (!result)
                return NotFound(new { message = "Rule not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error deleting rule", error = ex.Message });
        }
    }
}
