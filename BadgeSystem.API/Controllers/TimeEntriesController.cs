using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/time-entries")]
public class TimeEntriesController : BaseApiController
{
    private readonly TimeEntryService _timeEntryService;

    public TimeEntriesController(TimeEntryService timeEntryService)
    {
        _timeEntryService = timeEntryService;
    }

    [HttpPost]
    public async Task<ActionResult<TimeEntryDto>> CreateTimeEntry([FromBody] CreateTimeEntryRequest request)
    {
        var timeEntry = await _timeEntryService.CreateTimeEntryAsync(CurrentUserId, request);
        if (timeEntry == null)
            return BadRequest(new { message = "Badge non valido o timbratura duplicata" });
        return Ok(timeEntry);
    }

    [HttpPost("scan")]
    public async Task<ActionResult<TimeEntryDto>> ScanBadge([FromBody] ScanBadgeRequest request)
    {
        // Endpoint per la scansione del badge (da modalità lettore/NFC)
        // Determina automaticamente entry/exit e crea timbratura
        var result = await _timeEntryService.ScanAndCreateTimeEntryAsync(request.BadgeCode, request.BadgeType, request.DeviceInfo);
        if (result == null)
            return BadRequest(new { message = "Badge non valido o timbratura duplicata" });
        return Ok(result);
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<TimeEntryDto>>> GetMyTimeEntries([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        return await ExecuteAsync(() => _timeEntryService.GetUserTimeEntriesAsync(CurrentUserId, startDate, endDate));
    }

    [HttpGet("my/last")]
    public async Task<ActionResult<TimeEntryDto>> GetMyLastTimeEntry()
    {
        var entry = await _timeEntryService.GetLastTimeEntryAsync(CurrentUserId);
        if (entry == null)
            return NotFound(new { message = "Nessuna timbratura trovata" });
        return Ok(entry);
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<TimeEntryDto>>> GetUserTimeEntries(int userId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(() => _timeEntryService.GetUserTimeEntriesAsync(userId, startDate, endDate));
    }

    [HttpGet]
    public async Task<ActionResult<List<TimeEntryDto>>> GetAllTimeEntries([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _timeEntryService.GetAllTimeEntriesAsync(startDate, endDate));
    }

    [HttpGet("my/sessions")]
    public async Task<ActionResult<List<WorkSessionDto>>> GetMyWorkSessions([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        return await ExecuteAsync(() => _timeEntryService.GetUserWorkSessionsAsync(CurrentUserId, startDate, endDate));
    }

    [HttpGet("user/{userId}/sessions")]
    public async Task<ActionResult<List<WorkSessionDto>>> GetUserWorkSessions(int userId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(() => _timeEntryService.GetUserWorkSessionsAsync(userId, startDate, endDate));
    }
}

public class ScanBadgeRequest
{
    public string BadgeCode { get; set; } = string.Empty;
    public string BadgeType { get; set; } = string.Empty; // QRCode, NFC
    public string? DeviceInfo { get; set; }
}
