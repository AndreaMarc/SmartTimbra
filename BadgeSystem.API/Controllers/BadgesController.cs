using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/badges")]
public class BadgesController : BaseApiController
{
    private readonly BadgeService _badgeService;

    public BadgesController(BadgeService badgeService)
    {
        _badgeService = badgeService;
    }

    [HttpPost("physical")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> CreatePhysicalBadge([FromBody] CreatePhysicalBadgeRequest request)
    {
        EnsureIsAdmin();
        var badge = await _badgeService.CreatePhysicalBadgeAsync(request.UserId, request.BadgeCode);
        if (badge == null)
            return BadRequest(new { message = "Badge code già in uso o utente non trovato" });
        return Ok(badge);
    }

    [HttpGet("physical/user/{userId}")]
    public async Task<IActionResult> GetUserPhysicalBadges(int userId)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(() => _badgeService.GetUserPhysicalBadgesAsync(userId), true);
    }

    [HttpGet("physical")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllPhysicalBadges()
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _badgeService.GetAllPhysicalBadgesAsync(), true);
    }

    [HttpGet("lookup/{badgeCode}")]
    public async Task<ActionResult<object>> LookupBadge(string badgeCode)
    {
        var user = await _badgeService.GetUserByBadgeCodeAsync(badgeCode);
        if (user == null)
            return NotFound(new { message = "Badge non trovato" });

        return Ok(new
        {
            userId = user.Id,
            fullName = user.FullName,
            badgeCode = badgeCode,
            departmentName = user.Department?.Name
        });
    }

    [HttpDelete("physical/{badgeId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeactivatePhysicalBadge(int badgeId)
    {
        EnsureIsAdmin();
        var result = await _badgeService.DeactivatePhysicalBadgeAsync(badgeId);
        if (!result)
            return NotFound(new { message = "Badge non trovato" });
        return NoContent();
    }
}

public class CreatePhysicalBadgeRequest
{
    public int UserId { get; set; }
    public string BadgeCode { get; set; } = string.Empty;
}
