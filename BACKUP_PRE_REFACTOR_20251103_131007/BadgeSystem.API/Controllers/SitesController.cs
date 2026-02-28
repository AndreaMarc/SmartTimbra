using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/sites")]
[Authorize]
public class SitesController : ControllerBase
{
    private readonly SiteService _siteService;

    public SitesController(SiteService siteService)
    {
        _siteService = siteService;
    }

    [HttpGet]
    public async Task<ActionResult<List<SiteDto>>> GetAllSites([FromQuery] bool includeInactive = false)
    {
        try
        {
            var sites = await _siteService.GetAllSitesAsync(includeInactive);
            return Ok(sites);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving sites", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SiteDto>> GetSiteById(int id)
    {
        try
        {
            var site = await _siteService.GetSiteByIdAsync(id);
            if (site == null)
                return NotFound(new { message = "Site not found" });

            return Ok(site);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving site", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SiteDto>> CreateSite([FromBody] CreateSiteRequest request)
    {
        try
        {
            var site = await _siteService.CreateSiteAsync(request);
            return CreatedAtAction(nameof(GetSiteById), new { id = site.Id }, site);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error creating site", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<SiteDto>> UpdateSite(int id, [FromBody] UpdateSiteRequest request)
    {
        try
        {
            var site = await _siteService.UpdateSiteAsync(id, request);
            return Ok(site);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error updating site", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteSite(int id)
    {
        try
        {
            var result = await _siteService.DeleteSiteAsync(id);
            if (!result)
                return NotFound(new { message = "Site not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error deleting site", error = ex.Message });
        }
    }

    [HttpGet("{id}/employees")]
    public async Task<ActionResult<List<UserDto>>> GetSiteEmployees(int id)
    {
        try
        {
            var employees = await _siteService.GetSiteEmployeesAsync(id);
            return Ok(employees);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving site employees", error = ex.Message });
        }
    }

    [HttpGet("{id}/vehicles")]
    public async Task<ActionResult<List<VehicleDto>>> GetSiteVehicles(int id)
    {
        try
        {
            var vehicles = await _siteService.GetSiteVehiclesAsync(id);
            return Ok(vehicles);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving site vehicles", error = ex.Message });
        }
    }
}
