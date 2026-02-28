using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/training")]
[Authorize(Roles = "Admin,Manager")]
public class TrainingController : BaseApiController
{
    private readonly TrainingService _trainingService;
    private readonly ILogger<TrainingController> _logger;

    public TrainingController(TrainingService trainingService, ILogger<TrainingController> logger)
    {
        _trainingService = trainingService;
        _logger = logger;
    }

    // ============ Courses ============

    [HttpGet("courses")]
    public async Task<ActionResult<List<CourseDto>>> GetCourses([FromQuery] bool includeInactive = false)
    {
        return await ExecuteAsync(() => _trainingService.GetAllCoursesAsync(includeInactive));
    }

    [HttpGet("courses/{id}")]
    public async Task<ActionResult<CourseDto>> GetCourseById(int id)
    {
        var course = await _trainingService.GetCourseByIdAsync(id);
        if (course == null) return NotFound();
        return Ok(course);
    }

    [HttpPost("courses")]
    public async Task<ActionResult> CreateCourse([FromBody] CreateCourseDto dto)
    {
        EnsureIsAdminOrManager();
        var course = await _trainingService.CreateCourseAsync(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
    }

    [HttpPut("courses/{id}")]
    public async Task<ActionResult<CourseDto>> UpdateCourse(int id, [FromBody] UpdateCourseDto dto)
    {
        EnsureIsAdminOrManager();
        var course = await _trainingService.UpdateCourseAsync(id, dto);
        if (course == null) return NotFound();
        return Ok(course);
    }

    [HttpDelete("courses/{id}")]
    public async Task<ActionResult> DeleteCourse(int id)
    {
        EnsureIsAdminOrManager();
        var success = await _trainingService.DeleteCourseAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    // ============ Trainings ============

    [HttpGet("sessions")]
    public async Task<ActionResult<List<TrainingDto>>> GetTrainingSessions(
        [FromQuery] string? status = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null)
    {
        return await ExecuteAsync(() => _trainingService.GetAllTrainingsAsync(status, fromDate, toDate));
    }

    [HttpGet("sessions/{id}")]
    public async Task<ActionResult<TrainingDto>> GetTrainingById(int id)
    {
        var training = await _trainingService.GetTrainingByIdAsync(id);
        if (training == null) return NotFound();
        return Ok(training);
    }

    [HttpPost("sessions")]
    public async Task<ActionResult> CreateTraining([FromBody] CreateTrainingDto dto)
    {
        EnsureIsAdminOrManager();
        var training = await _trainingService.CreateTrainingAsync(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetTrainingById), new { id = training.Id }, training);
    }

    [HttpPut("sessions/{id}")]
    public async Task<ActionResult<TrainingDto>> UpdateTraining(int id, [FromBody] UpdateTrainingDto dto)
    {
        EnsureIsAdminOrManager();
        var training = await _trainingService.UpdateTrainingAsync(id, dto);
        if (training == null) return NotFound();
        return Ok(training);
    }

    [HttpDelete("sessions/{id}")]
    public async Task<ActionResult> DeleteTraining(int id)
    {
        EnsureIsAdminOrManager();
        var success = await _trainingService.DeleteTrainingAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    // ============ Participants ============

    [HttpPost("enroll")]
    public async Task<ActionResult<TrainingParticipantDto>> EnrollParticipant([FromBody] EnrollParticipantDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _trainingService.EnrollParticipantAsync(dto));
    }

    [HttpPost("participants/{id}/attendance")]
    public async Task<ActionResult<TrainingParticipantDto>> RecordAttendance(int id, [FromBody] RecordAttendanceDto dto)
    {
        EnsureIsAdminOrManager();
        var participant = await _trainingService.RecordAttendanceAsync(id, dto);
        if (participant == null) return NotFound();
        return Ok(participant);
    }

    [HttpPost("participants/{id}/completion")]
    public async Task<ActionResult<TrainingParticipantDto>> RecordCompletion(int id, [FromBody] RecordCompletionDto dto)
    {
        EnsureIsAdminOrManager();
        var participant = await _trainingService.RecordCompletionAsync(id, dto);
        if (participant == null) return NotFound();
        return Ok(participant);
    }

    [HttpPost("participants/{id}/rating")]
    public async Task<ActionResult<TrainingParticipantDto>> RateTraining(int id, [FromBody] RateTrainingDto dto)
    {
        var participant = await _trainingService.RateTrainingAsync(id, dto);
        if (participant == null) return NotFound();
        return Ok(participant);
    }

    // ============ Skills ============

    [HttpGet("skills")]
    public async Task<ActionResult<List<SkillDto>>> GetSkills([FromQuery] bool includeInactive = false)
    {
        return await ExecuteAsync(() => _trainingService.GetAllSkillsAsync(includeInactive));
    }

    [HttpGet("skills/{id}")]
    public async Task<ActionResult<SkillDto>> GetSkillById(int id)
    {
        var skill = await _trainingService.GetSkillByIdAsync(id);
        if (skill == null) return NotFound();
        return Ok(skill);
    }

    [HttpPost("skills")]
    public async Task<ActionResult> CreateSkill([FromBody] CreateSkillDto dto)
    {
        EnsureIsAdminOrManager();
        var skill = await _trainingService.CreateSkillAsync(dto);
        return CreatedAtAction(nameof(GetSkillById), new { id = skill.Id }, skill);
    }

    // ============ Dashboard ============

    [HttpGet("dashboard")]
    public async Task<ActionResult<TrainingDashboardDto>> GetDashboard()
    {
        return await ExecuteAsync(() => _trainingService.GetDashboardAsync());
    }
}
