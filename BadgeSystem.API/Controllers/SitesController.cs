using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/sites")]
public class SitesController : BaseApiController
{
    private readonly SiteService _siteService;

    public SitesController(SiteService siteService)
    {
        _siteService = siteService;
    }

    /// <summary>
    /// Gets all sites with optional filter for inactive sites
    /// </summary>
    /// <param name="includeInactive">Include inactive sites in results</param>
    /// <returns>List of sites</returns>
    [HttpGet]
    public async Task<ActionResult<List<SiteDto>>> GetAllSites([FromQuery] bool includeInactive = false)
    {
        return await ExecuteAsync(() => _siteService.GetAllSitesAsync(includeInactive));
    }

    /// <summary>
    /// Gets a specific site by ID
    /// </summary>
    /// <param name="id">Site ID</param>
    /// <returns>Site details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<SiteDto>> GetSiteById(int id)
    {
        return await ExecuteAsync(async () =>
        {
            var site = await _siteService.GetSiteByIdAsync(id);
            return site ?? throw new KeyNotFoundException($"Site with ID {id} not found");
        });
    }

    /// <summary>
    /// Creates a new site (Admin only)
    /// </summary>
    /// <param name="request">Site creation data</param>
    /// <returns>Created site</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateSite([FromBody] CreateSiteRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var site = await _siteService.CreateSiteAsync(request);
            return CreatedAtAction(nameof(GetSiteById), new { id = site.Id }, site);
        }, true);
    }

    /// <summary>
    /// Updates an existing site (Admin only)
    /// </summary>
    /// <param name="id">Site ID</param>
    /// <param name="request">Updated site data</param>
    /// <returns>Updated site</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SiteDto>> UpdateSite(int id, [FromBody] UpdateSiteRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var site = await _siteService.UpdateSiteAsync(id, request);
            return site ?? throw new KeyNotFoundException($"Site with ID {id} not found");
        });
    }

    /// <summary>
    /// Deletes a site permanently (Admin only)
    /// </summary>
    /// <param name="id">Site ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteSite(int id)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var result = await _siteService.DeleteSiteAsync(id);
            if (!result)
                throw new KeyNotFoundException($"Site with ID {id} not found");
            return NoContent();
        }, true);
    }

    /// <summary>
    /// Gets all employees assigned to a specific site
    /// </summary>
    /// <param name="id">Site ID</param>
    /// <returns>List of employees at the site</returns>
    [HttpGet("{id}/employees")]
    public async Task<ActionResult<List<UserDto>>> GetSiteEmployees(int id)
    {
        return await ExecuteAsync(() => _siteService.GetSiteEmployeesAsync(id));
    }

    /// <summary>
    /// Gets all vehicles assigned to a specific site
    /// </summary>
    /// <param name="id">Site ID</param>
    /// <returns>List of vehicles at the site</returns>
    [HttpGet("{id}/vehicles")]
    public async Task<ActionResult<List<VehicleDto>>> GetSiteVehicles(int id)
    {
        return await ExecuteAsync(() => _siteService.GetSiteVehiclesAsync(id));
    }
}
