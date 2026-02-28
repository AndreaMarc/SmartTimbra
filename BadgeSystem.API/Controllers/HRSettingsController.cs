using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/hr-settings")]
[Authorize(Roles = "Admin,Manager")]
public class HRSettingsController : BaseApiController
{
    private readonly HRSettingsService _hrSettingsService;

    public HRSettingsController(HRSettingsService hrSettingsService)
    {
        _hrSettingsService = hrSettingsService;
    }

    [HttpGet]
    public async Task<ActionResult<HRSettingsDto>> GetSettings()
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _hrSettingsService.GetSettingsAsync());
    }

    [HttpPut]
    public async Task<ActionResult<HRSettingsDto>> UpdateSettings([FromBody] UpdateHRSettingsRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _hrSettingsService.UpdateSettingsAsync(request));
    }

    [HttpPost("toggle")]
    public async Task<ActionResult<object>> ToggleModule()
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(async () =>
        {
            var isEnabled = await _hrSettingsService.ToggleModuleAsync();
            return new { isEnabled, message = isEnabled ? "HR Module enabled" : "HR Module disabled" };
        });
    }
}
