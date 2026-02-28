using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/project")]
[Authorize(Roles = "Admin,Manager")]
public class ProjectController : BaseApiController
{
    private readonly ProjectService _projectService;
    private readonly ILogger<ProjectController> _logger;

    public ProjectController(ProjectService projectService, ILogger<ProjectController> logger)
    {
        _projectService = projectService;
        _logger = logger;
    }

    // ============ Projects ============

    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAllProjects([FromQuery] string? status = null)
    {
        return await ExecuteAsync(() => _projectService.GetAllProjectsAsync(status));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectDto>> GetProjectById(int id)
    {
        var project = await _projectService.GetProjectByIdAsync(id);
        if (project == null) return NotFound();
        return Ok(project);
    }

    [HttpPost]
    public async Task<ActionResult> CreateProject([FromBody] CreateProjectDto dto)
    {
        EnsureIsAdminOrManager();
        var project = await _projectService.CreateProjectAsync(dto);
        return CreatedAtAction(nameof(GetProjectById), new { id = project.Id }, project);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProjectDto>> UpdateProject(int id, [FromBody] UpdateProjectDto dto)
    {
        EnsureIsAdminOrManager();
        var project = await _projectService.UpdateProjectAsync(id, dto);
        if (project == null) return NotFound();
        return Ok(project);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteProject(int id)
    {
        EnsureIsAdminOrManager();
        var success = await _projectService.DeleteProjectAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpGet("{id}/stats")]
    public async Task<ActionResult<ProjectStatsDto>> GetProjectStats(int id)
    {
        var stats = await _projectService.GetProjectStatsAsync(id);
        if (stats == null) return NotFound();
        return Ok(stats);
    }

    // ============ Assignments ============

    [HttpGet("assignments")]
    public async Task<ActionResult<List<ProjectAssignmentDto>>> GetAssignments(
        [FromQuery] int? projectId = null,
        [FromQuery] int? userId = null)
    {
        return await ExecuteAsync(() => _projectService.GetAssignmentsAsync(projectId, userId));
    }

    [HttpPost("assignments")]
    public async Task<ActionResult<ProjectAssignmentDto>> CreateAssignment([FromBody] CreateProjectAssignmentDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _projectService.CreateAssignmentAsync(dto));
    }

    [HttpDelete("assignments/{id}")]
    public async Task<ActionResult> DeleteAssignment(int id)
    {
        EnsureIsAdminOrManager();
        var success = await _projectService.DeleteAssignmentAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    // ============ Time Entries ============

    [HttpGet("timeentries")]
    public async Task<ActionResult<List<ProjectTimeEntryDto>>> GetTimeEntries(
        [FromQuery] int? projectId = null,
        [FromQuery] int? userId = null,
        [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null,
        [FromQuery] string? status = null)
    {
        return await ExecuteAsync(() => _projectService.GetTimeEntriesAsync(projectId, userId, startDate, endDate, status));
    }

    [HttpPost("timeentries")]
    public async Task<ActionResult<ProjectTimeEntryDto>> CreateTimeEntry([FromBody] CreateProjectTimeEntryDto dto)
    {
        return await ExecuteAsync(() => _projectService.CreateTimeEntryAsync(dto));
    }

    [HttpPost("timeentries/{id}/approve")]
    public async Task<ActionResult<ProjectTimeEntryDto>> ApproveTimeEntry(int id)
    {
        EnsureIsAdminOrManager();
        var entry = await _projectService.ApproveTimeEntryAsync(id, CurrentUserId);
        if (entry == null) return NotFound("Time entry not found or cannot be approved");
        return Ok(entry);
    }

    [HttpPost("timeentries/{id}/reject")]
    public async Task<ActionResult<ProjectTimeEntryDto>> RejectTimeEntry(int id)
    {
        EnsureIsAdminOrManager();
        var entry = await _projectService.RejectTimeEntryAsync(id, CurrentUserId);
        if (entry == null) return NotFound("Time entry not found or cannot be rejected");
        return Ok(entry);
    }

    [HttpDelete("timeentries/{id}")]
    public async Task<ActionResult> DeleteTimeEntry(int id)
    {
        EnsureIsAdminOrManager();
        var success = await _projectService.DeleteTimeEntryAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    // ============ Tasks ============

    [HttpGet("tasks")]
    public async Task<ActionResult<List<ProjectTaskDto>>> GetTasks(
        [FromQuery] int projectId,
        [FromQuery] string? status = null)
    {
        return await ExecuteAsync(() => _projectService.GetTasksAsync(projectId, status));
    }

    [HttpPost("tasks")]
    public async Task<ActionResult<ProjectTaskDto>> CreateTask([FromBody] CreateProjectTaskDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _projectService.CreateTaskAsync(dto));
    }

    [HttpPut("tasks/{id}")]
    public async Task<ActionResult<ProjectTaskDto>> UpdateTask(int id, [FromBody] CreateProjectTaskDto dto)
    {
        EnsureIsAdminOrManager();
        var task = await _projectService.UpdateTaskAsync(id, dto);
        if (task == null) return NotFound();
        return Ok(task);
    }

    [HttpDelete("tasks/{id}")]
    public async Task<ActionResult> DeleteTask(int id)
    {
        EnsureIsAdminOrManager();
        var success = await _projectService.DeleteTaskAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    // ============ Dashboard ============

    [HttpGet("dashboard")]
    public async Task<ActionResult<ProjectDashboardDto>> GetDashboard()
    {
        return await ExecuteAsync(() => _projectService.GetDashboardAsync());
    }
}
