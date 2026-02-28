using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/hr/settings")]
[Authorize(Roles = "Admin")]
public class HRSettingsController : ControllerBase
{
    private readonly HRSettingsService _hrSettingsService;

    public HRSettingsController(HRSettingsService hrSettingsService)
    {
        _hrSettingsService = hrSettingsService;
    }

    [HttpGet]
    public async Task<ActionResult<HRSettingsDto>> GetSettings()
    {
        try
        {
            var settings = await _hrSettingsService.GetSettingsAsync();
            return Ok(settings);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving HR settings", error = ex.Message });
        }
    }

    [HttpPut]
    public async Task<ActionResult<HRSettingsDto>> UpdateSettings([FromBody] UpdateHRSettingsRequest request)
    {
        try
        {
            var settings = await _hrSettingsService.UpdateSettingsAsync(request);
            return Ok(settings);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error updating HR settings", error = ex.Message });
        }
    }

    [HttpPost("toggle")]
    public async Task<ActionResult<object>> ToggleModule()
    {
        try
        {
            var isEnabled = await _hrSettingsService.ToggleModuleAsync();
            return Ok(new { isEnabled, message = isEnabled ? "HR Module enabled" : "HR Module disabled" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error toggling HR module", error = ex.Message });
        }
    }
}
