using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TimeEntriesController : ControllerBase
{
    private readonly TimeEntryService _timeEntryService;

    public TimeEntriesController(TimeEntryService timeEntryService)
    {
        _timeEntryService = timeEntryService;
    }

    private User? GetCurrentUser()
    {
        return HttpContext.Items["User"] as User;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTimeEntry([FromBody] CreateTimeEntryRequest request)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var timeEntry = await _timeEntryService.CreateTimeEntryAsync(currentUser.Id, request);

        if (timeEntry == null)
            return BadRequest(new { message = "Badge non valido o timbratura duplicata" });

        return Ok(timeEntry);
    }

    [HttpPost("scan")]
    public async Task<IActionResult> ScanBadge([FromBody] ScanBadgeRequest request)
    {
        // Endpoint per la scansione del badge (da modalità lettore/NFC)
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Determina automaticamente entry/exit e crea timbratura
        var result = await _timeEntryService.ScanAndCreateTimeEntryAsync(request.BadgeCode, request.BadgeType, request.DeviceInfo);

        if (result == null)
            return BadRequest(new { message = "Badge non valido o timbratura duplicata" });

        return Ok(result);
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyTimeEntries([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        var entries = await _timeEntryService.GetUserTimeEntriesAsync(currentUser.Id, startDate, endDate);
        return Ok(entries);
    }

    [HttpGet("my/last")]
    public async Task<IActionResult> GetMyLastTimeEntry()
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        var entry = await _timeEntryService.GetLastTimeEntryAsync(currentUser.Id);

        if (entry == null)
            return NotFound(new { message = "Nessuna timbratura trovata" });

        return Ok(entry);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserTimeEntries(int userId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Solo admin, manager del reparto, o l'utente stesso possono vedere le timbrature
        if (currentUser.Role == "Employee" && currentUser.Id != userId)
            return Forbid();

        var entries = await _timeEntryService.GetUserTimeEntriesAsync(userId, startDate, endDate);
        return Ok(entries);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllTimeEntries([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        var entries = await _timeEntryService.GetAllTimeEntriesAsync(startDate, endDate);
        return Ok(entries);
    }

    [HttpGet("my/sessions")]
    public async Task<IActionResult> GetMyWorkSessions([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        var sessions = await _timeEntryService.GetUserWorkSessionsAsync(currentUser.Id, startDate, endDate);
        return Ok(sessions);
    }

    [HttpGet("user/{userId}/sessions")]
    public async Task<IActionResult> GetUserWorkSessions(int userId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Solo admin, manager del reparto, o l'utente stesso
        if (currentUser.Role == "Employee" && currentUser.Id != userId)
            return Forbid();

        var sessions = await _timeEntryService.GetUserWorkSessionsAsync(userId, startDate, endDate);
        return Ok(sessions);
    }
}

public class ScanBadgeRequest
{
    public string BadgeCode { get; set; } = string.Empty;
    public string BadgeType { get; set; } = string.Empty; // QRCode, NFC
    public string? DeviceInfo { get; set; }
}
