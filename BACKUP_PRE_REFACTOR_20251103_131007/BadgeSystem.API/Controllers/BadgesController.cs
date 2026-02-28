using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BadgesController : ControllerBase
{
    private readonly BadgeService _badgeService;

    public BadgesController(BadgeService badgeService)
    {
        _badgeService = badgeService;
    }

    private User? GetCurrentUser()
    {
        return HttpContext.Items["User"] as User;
    }

    [HttpPost("physical")]
    public async Task<IActionResult> CreatePhysicalBadge([FromBody] CreatePhysicalBadgeRequest request)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        var badge = await _badgeService.CreatePhysicalBadgeAsync(request.UserId, request.BadgeCode);

        if (badge == null)
            return BadRequest(new { message = "Badge code già in uso o utente non trovato" });

        return Ok(badge);
    }

    [HttpGet("physical/user/{userId}")]
    public async Task<IActionResult> GetUserPhysicalBadges(int userId)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        // Solo admin può vedere i badge di altri utenti
        if (currentUser.Role != "Admin" && currentUser.Id != userId)
            return Forbid();

        var badges = await _badgeService.GetUserPhysicalBadgesAsync(userId);
        return Ok(badges);
    }

    [HttpGet("physical")]
    public async Task<IActionResult> GetAllPhysicalBadges()
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

        var badges = await _badgeService.GetAllPhysicalBadgesAsync();
        return Ok(badges);
    }

    [HttpGet("lookup/{badgeCode}")]
    public async Task<IActionResult> LookupBadge(string badgeCode)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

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
    public async Task<IActionResult> DeactivatePhysicalBadge(int badgeId)
    {
        var currentUser = GetCurrentUser();
        if (currentUser == null)
            return Unauthorized();

        if (currentUser.Role != "Admin")
            return Forbid();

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
