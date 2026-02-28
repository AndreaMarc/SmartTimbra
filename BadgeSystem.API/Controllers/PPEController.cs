using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/ppe")]
public class PPEController : BaseApiController
{
    private readonly PPEService _ppeService;

    public PPEController(PPEService ppeService)
    {
        _ppeService = ppeService;
    }

    // Dashboard

    [HttpGet("dashboard")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPEDashboardDto>> GetDashboard()
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _ppeService.GetDashboardAsync());
    }

    // PPE Types

    [HttpGet("types")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<PPETypeDto>>> GetAllTypes([FromQuery] bool includeInactive = false)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _ppeService.GetAllPPETypesAsync(includeInactive));
    }

    [HttpGet("types/{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPETypeDto>> GetTypeById(int id)
    {
        EnsureIsAdminOrManager();
        var type = await _ppeService.GetPPETypeByIdAsync(id);
        if (type == null)
            return NotFound(new { message = "PPE type not found" });
        return Ok(type);
    }

    [HttpPost("types")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PPETypeDto>> CreateType([FromBody] CreatePPETypeDto dto)
    {
        EnsureIsAdmin();
        var type = await _ppeService.CreatePPETypeAsync(dto);
        return CreatedAtAction(nameof(GetTypeById), new { id = type.Id }, type);
    }

    [HttpPut("types/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PPETypeDto>> UpdateType(int id, [FromBody] UpdatePPETypeDto dto)
    {
        EnsureIsAdmin();
        var type = await _ppeService.UpdatePPETypeAsync(id, dto);
        if (type == null)
            return NotFound(new { message = "PPE type not found" });
        return Ok(type);
    }

    [HttpDelete("types/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteType(int id)
    {
        EnsureIsAdmin();
        var result = await _ppeService.DeletePPETypeAsync(id);
        if (!result)
            return NotFound(new { message = "PPE type not found" });
        return NoContent();
    }

    // PPE Items

    [HttpGet("items")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<PPEItemDto>>> GetAllItems([FromQuery] int? typeId = null, [FromQuery] string? status = null)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _ppeService.GetAllPPEItemsAsync(typeId, status));
    }

    [HttpGet("items/{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPEItemDto>> GetItemById(int id)
    {
        EnsureIsAdminOrManager();
        var item = await _ppeService.GetPPEItemByIdAsync(id);
        if (item == null)
            return NotFound(new { message = "PPE item not found" });
        return Ok(item);
    }

    [HttpPost("items")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PPEItemDto>> CreateItem([FromBody] CreatePPEItemDto dto)
    {
        EnsureIsAdmin();
        var item = await _ppeService.CreatePPEItemAsync(dto);
        return CreatedAtAction(nameof(GetItemById), new { id = item.Id }, item);
    }

    [HttpPut("items/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<PPEItemDto>> UpdateItem(int id, [FromBody] UpdatePPEItemDto dto)
    {
        EnsureIsAdmin();
        var item = await _ppeService.UpdatePPEItemAsync(id, dto);
        if (item == null)
            return NotFound(new { message = "PPE item not found" });
        return Ok(item);
    }

    // PPE Assignments

    [HttpGet("assignments/user/{userId}")]
    public async Task<ActionResult<List<PPEAssignmentDto>>> GetAssignmentsByUser(int userId, [FromQuery] bool activeOnly = true)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(() => _ppeService.GetAssignmentsByUserAsync(userId, activeOnly));
    }

    [HttpPost("assignments")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPEAssignmentDto>> AssignPPE([FromBody] CreatePPEAssignmentDto dto)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(async () =>
        {
            var assignment = await _ppeService.AssignPPEAsync(dto, CurrentUserId);
            return assignment;
        });
    }

    [HttpPost("assignments/{id}/return")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<PPEAssignmentDto>> ReturnPPE(int id, [FromBody] ReturnPPEDto dto)
    {
        EnsureIsAdminOrManager();
        var assignment = await _ppeService.ReturnPPEAsync(id, dto);
        if (assignment == null)
            return NotFound(new { message = "PPE assignment not found" });
        return Ok(assignment);
    }

    [HttpPost("assignments/{id}/acknowledge")]
    public async Task<ActionResult<PPEAssignmentDto>> AcknowledgePPE(int id)
    {
        var assignment = await _ppeService.AcknowledgePPEAsync(id);
        if (assignment == null)
            return NotFound(new { message = "PPE assignment not found" });
        return Ok(assignment);
    }
}
