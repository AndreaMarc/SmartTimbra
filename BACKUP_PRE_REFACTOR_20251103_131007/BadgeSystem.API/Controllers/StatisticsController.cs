using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    private readonly StatisticsService _statisticsService;

    public StatisticsController(StatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    private User? GetCurrentUser()
    {
        return HttpContext.Items["User"] as User;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardStats()
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        var stats = await _statisticsService.GetDashboardStatsAsync();
        return Ok(stats);
    }

    [HttpGet("department/{departmentId}")]
    public async Task<IActionResult> GetDepartmentStats(int departmentId)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Manager può vedere solo il proprio reparto
        if (currentUser.Role == "Manager" && currentUser.DepartmentId != departmentId)
            return Forbid();

        if (currentUser.Role == "Employee")
            return Forbid();

        var stats = await _statisticsService.GetDepartmentStatsAsync(departmentId);
        return Ok(stats);
    }

    [HttpGet("present")]
    public async Task<IActionResult> GetPresentEmployees([FromQuery] int? departmentId = null)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Manager può vedere solo il proprio reparto
        if (currentUser.Role == "Manager")
        {
            if (departmentId.HasValue && currentUser.DepartmentId != departmentId)
                return Forbid();

            departmentId = currentUser.DepartmentId;
        }

        if (currentUser.Role == "Employee")
            return Forbid();

        var present = await _statisticsService.GetPresentEmployeesAsync(departmentId);
        return Ok(present);
    }

    [HttpGet("absent")]
    public async Task<IActionResult> GetAbsentEmployees([FromQuery] int? departmentId = null)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Manager può vedere solo il proprio reparto
        if (currentUser.Role == "Manager")
        {
            if (departmentId.HasValue && currentUser.DepartmentId != departmentId)
                return Forbid();

            departmentId = currentUser.DepartmentId;
        }

        if (currentUser.Role == "Employee")
            return Forbid();

        var absent = await _statisticsService.GetAbsentEmployeesAsync(departmentId);
        return Ok(absent);
    }
}
