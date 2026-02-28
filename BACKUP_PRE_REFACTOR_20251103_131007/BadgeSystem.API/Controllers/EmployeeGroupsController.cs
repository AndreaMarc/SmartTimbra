using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[ApiController]
[Route("api/employeegroups")]
[Authorize]
public class EmployeeGroupsController : ControllerBase
{
    private readonly EmployeeGroupService _groupService;

    public EmployeeGroupsController(EmployeeGroupService groupService)
    {
        _groupService = groupService;
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeGroupDto>>> GetAllGroups([FromQuery] bool includeInactive = false)
    {
        try
        {
            var groups = await _groupService.GetAllGroupsAsync(includeInactive);
            return Ok(groups);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving groups", error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeGroupDto>> GetGroupById(int id, [FromQuery] bool includeMembers = false)
    {
        try
        {
            var group = await _groupService.GetGroupByIdAsync(id, includeMembers);
            if (group == null)
                return NotFound(new { message = "Group not found" });

            return Ok(group);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving group", error = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeGroupDto>> CreateGroup([FromBody] CreateEmployeeGroupRequest request)
    {
        try
        {
            var group = await _groupService.CreateGroupAsync(request);
            return CreatedAtAction(nameof(GetGroupById), new { id = group.Id }, group);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error creating group", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeGroupDto>> UpdateGroup(int id, [FromBody] UpdateEmployeeGroupRequest request)
    {
        try
        {
            var group = await _groupService.UpdateGroupAsync(id, request);
            return Ok(group);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error updating group", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteGroup(int id)
    {
        try
        {
            var result = await _groupService.DeleteGroupAsync(id);
            if (!result)
                return NotFound(new { message = "Group not found" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error deleting group", error = ex.Message });
        }
    }

    [HttpGet("{id}/members")]
    public async Task<ActionResult<List<UserGroupDto>>> GetGroupMembers(int id)
    {
        try
        {
            var members = await _groupService.GetGroupMembersAsync(id);
            return Ok(members);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving group members", error = ex.Message });
        }
    }

    [HttpPost("{id}/members")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<UserGroupDto>> AddMember(int id, [FromBody] AddMemberToGroupRequest request)
    {
        try
        {
            var member = await _groupService.AddMemberAsync(id, request);
            return Ok(member);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error adding member to group", error = ex.Message });
        }
    }

    [HttpDelete("{id}/members/{userId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> RemoveMember(int id, int userId)
    {
        try
        {
            var result = await _groupService.RemoveMemberAsync(id, userId);
            if (!result)
                return NotFound(new { message = "Member not found in group" });

            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error removing member from group", error = ex.Message });
        }
    }
}
