using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class HRSettingsService
{
    private readonly ApplicationDbContext _context;

    public HRSettingsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<HRSettingsDto> GetSettingsAsync()
    {
        var settings = await GetOrCreateSettingsAsync();

        return new HRSettingsDto
        {
            Id = settings.Id,
            IsEnabled = settings.IsEnabled,
            OvertimeThresholdMinutes = settings.OvertimeThresholdMinutes,
            WeeklyWorkHours = settings.WeeklyWorkHours,
            DailyWorkHours = settings.DailyWorkHours,
            BreakMinutes = settings.BreakMinutes,
            OvertimeCalculationMode = settings.OvertimeCalculationMode
        };
    }

    public async Task<HRSettingsDto> UpdateSettingsAsync(UpdateHRSettingsRequest request)
    {
        var settings = await GetOrCreateSettingsAsync();

        if (request.IsEnabled.HasValue)
            settings.IsEnabled = request.IsEnabled.Value;

        if (request.OvertimeThresholdMinutes.HasValue)
            settings.OvertimeThresholdMinutes = request.OvertimeThresholdMinutes.Value;

        if (request.WeeklyWorkHours.HasValue)
            settings.WeeklyWorkHours = request.WeeklyWorkHours.Value;

        if (request.DailyWorkHours.HasValue)
            settings.DailyWorkHours = request.DailyWorkHours.Value;

        if (request.BreakMinutes.HasValue)
            settings.BreakMinutes = request.BreakMinutes.Value;

        if (!string.IsNullOrEmpty(request.OvertimeCalculationMode))
            settings.OvertimeCalculationMode = request.OvertimeCalculationMode;

        settings.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new HRSettingsDto
        {
            Id = settings.Id,
            IsEnabled = settings.IsEnabled,
            OvertimeThresholdMinutes = settings.OvertimeThresholdMinutes,
            WeeklyWorkHours = settings.WeeklyWorkHours,
            DailyWorkHours = settings.DailyWorkHours,
            BreakMinutes = settings.BreakMinutes,
            OvertimeCalculationMode = settings.OvertimeCalculationMode
        };
    }

    public async Task<bool> ToggleModuleAsync()
    {
        var settings = await GetOrCreateSettingsAsync();
        settings.IsEnabled = !settings.IsEnabled;
        settings.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return settings.IsEnabled;
    }

    public async Task<bool> IsModuleEnabledAsync()
    {
        var settings = await _context.HRSettings.FirstOrDefaultAsync();
        return settings?.IsEnabled ?? false;
    }

    private async Task<HRSettings> GetOrCreateSettingsAsync()
    {
        var settings = await _context.HRSettings.FirstOrDefaultAsync();

        if (settings == null)
        {
            settings = new HRSettings
            {
                IsEnabled = false,
                OvertimeThresholdMinutes = 0,
                WeeklyWorkHours = 40,
                DailyWorkHours = 8,
                BreakMinutes = 60,
                OvertimeCalculationMode = "daily"
            };

            _context.HRSettings.Add(settings);
            await _context.SaveChangesAsync();
        }

        return settings;
    }
}
