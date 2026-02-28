using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/ppe/requests")]
public class PPERequestController : BaseApiController
{
    private readonly PPERequestService _requestService;

    public PPERequestController(PPERequestService requestService)
    {
        _requestService = requestService;
    }

    /// <summary>
    /// Ottiene tutte le richieste DPI (Admin/Manager)
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<PPERequestDto>>> GetAll([FromQuery] string? status = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _requestService.GetAllRequestsAsync(status, null));
    }

    /// <summary>
    /// Ottiene le richieste DPI dell'utente corrente
    /// </summary>
    [HttpGet("my")]
    [Authorize]
    public async Task<ActionResult<List<PPERequestDto>>> GetMyRequests()
    {
        var userId = CurrentUserId;
        return await ExecuteAsync(() => _requestService.GetAllRequestsAsync(null, userId));
    }

    /// <summary>
    /// Ottiene statistiche generali richieste DPI (Admin/Manager)
    /// </summary>
    [HttpGet("statistics")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<object>> GetStatistics()
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _requestService.GetRequestStatisticsAsync());
    }

    /// <summary>
    /// Ottiene statistiche richieste di un utente (Admin/Manager)
    /// </summary>
    [HttpGet("stats/{userId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPERequestStatsDto>> GetStats(int userId)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _requestService.GetUserRequestStatsAsync(userId));
    }

    /// <summary>
    /// Ottiene statistiche richieste dell'utente corrente
    /// </summary>
    [HttpGet("my/stats")]
    [Authorize]
    public async Task<ActionResult<PPERequestStatsDto>> GetMyStats()
    {
        var userId = CurrentUserId;
        return await ExecuteAsync(() => _requestService.GetUserRequestStatsAsync(userId));
    }

    /// <summary>
    /// Ottiene una richiesta tramite numero ticket
    /// </summary>
    [HttpGet("ticket/{ticketNumber}")]
    [Authorize]
    public async Task<ActionResult<PPERequestDto>> GetByTicketNumber(string ticketNumber)
    {
        var request = await _requestService.GetRequestByTicketNumberAsync(ticketNumber);

        if (request == null)
            return NotFound(new { message = "Request not found" });

        // Verifica permessi
        var userId = CurrentUserId;
        var isAdminOrManager = IsAdminOrManager;

        if (!isAdminOrManager && request.UserId != userId)
            return Forbid();

        return Ok(request);
    }

    /// <summary>
    /// Ottiene dettagli di una richiesta specifica
    /// </summary>
    [HttpGet("{id}")]
    [Authorize]
    public async Task<ActionResult<PPERequestDto>> GetById(int id)
    {
        var request = await _requestService.GetRequestByIdAsync(id);

        if (request == null)
            return NotFound(new { message = "Request not found" });

        // Verifica permessi: utente può vedere solo le proprie richieste, Admin/Manager possono vedere tutte
        var userId = CurrentUserId;
        var isAdminOrManager = IsAdminOrManager;

        if (!isAdminOrManager && request.UserId != userId)
            return Forbid();

        return Ok(request);
    }

    /// <summary>
    /// Crea una nuova richiesta DPI
    /// </summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<PPERequestDto>> Create([FromBody] CreatePPERequestDto dto)
    {
        var userId = CurrentUserId;
        var request = await _requestService.CreateRequestAsync(userId, dto);
        return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
    }

    /// <summary>
    /// Approva una richiesta DPI (Admin/Manager)
    /// </summary>
    [HttpPost("{id}/approve")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPERequestDto>> Approve(int id, [FromBody] ApproveRejectPPERequestDto dto)
    {
        EnsureIsAdminOrManager();
        var approvedBy = CurrentUserId;

        return await ExecuteAsync(() => _requestService.ApproveRequestAsync(id, approvedBy, dto));
    }

    /// <summary>
    /// Rifiuta una richiesta DPI (Admin/Manager)
    /// </summary>
    [HttpPost("{id}/reject")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPERequestDto>> Reject(int id, [FromBody] ApproveRejectPPERequestDto dto)
    {
        EnsureIsAdminOrManager();

        if (string.IsNullOrWhiteSpace(dto.Notes))
            return BadRequest(new { message = "Rejection reason is required" });

        var rejectedBy = CurrentUserId;
        return await ExecuteAsync(() => _requestService.RejectRequestAsync(id, rejectedBy, dto));
    }

    /// <summary>
    /// Evade una richiesta DPI assegnando un articolo (Admin/Manager)
    /// </summary>
    [HttpPost("{id}/fulfill")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPERequestDto>> Fulfill(int id, [FromBody] FulfillPPERequestDto dto)
    {
        EnsureIsAdminOrManager();
        var assignedBy = CurrentUserId;

        return await ExecuteAsync(() => _requestService.FulfillRequestAsync(id, dto, assignedBy));
    }
}
