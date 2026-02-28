using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/employee-groups")]
public class EmployeeGroupsController : BaseApiController
{
    private readonly EmployeeGroupService _groupService;

    public EmployeeGroupsController(EmployeeGroupService groupService)
    {
        _groupService = groupService;
    }

    /// <summary>
    /// Gets all employee groups with optional filter for inactive groups
    /// </summary>
    /// <param name="includeInactive">Include inactive groups in results</param>
    /// <returns>List of employee groups</returns>
    [HttpGet]
    public async Task<ActionResult<List<EmployeeGroupDto>>> GetAllGroups([FromQuery] bool includeInactive = false)
    {
        return await ExecuteAsync(() => _groupService.GetAllGroupsAsync(includeInactive));
    }

    /// <summary>
    /// Gets a specific employee group by ID
    /// </summary>
    /// <param name="id">Employee group ID</param>
    /// <param name="includeMembers">Include group members in response</param>
    /// <returns>Employee group details</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeGroupDto>> GetGroupById(int id, [FromQuery] bool includeMembers = false)
    {
        return await ExecuteAsync(async () =>
        {
            var group = await _groupService.GetGroupByIdAsync(id, includeMembers);
            return group ?? throw new KeyNotFoundException($"Employee group with ID {id} not found");
        });
    }

    /// <summary>
    /// Creates a new employee group (Admin only)
    /// </summary>
    /// <param name="request">Employee group creation data</param>
    /// <returns>Created employee group</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateGroup([FromBody] CreateEmployeeGroupRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var group = await _groupService.CreateGroupAsync(request);
            return CreatedAtAction(nameof(GetGroupById), new { id = group.Id }, group);
        }, true);
    }

    /// <summary>
    /// Updates an existing employee group (Admin only)
    /// </summary>
    /// <param name="id">Employee group ID</param>
    /// <param name="request">Updated employee group data</param>
    /// <returns>Updated employee group</returns>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeGroupDto>> UpdateGroup(int id, [FromBody] UpdateEmployeeGroupRequest request)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _groupService.UpdateGroupAsync(id, request));
    }

    /// <summary>
    /// Deletes an employee group permanently (Admin only)
    /// </summary>
    /// <param name="id">Employee group ID</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteGroup(int id)
    {
        EnsureIsAdmin();
        return await ExecuteAsync(async () =>
        {
            var result = await _groupService.DeleteGroupAsync(id);
            if (!result)
                throw new KeyNotFoundException($"Employee group with ID {id} not found");
            return NoContent();
        }, true);
    }

    /// <summary>
    /// Gets all members of a specific employee group
    /// </summary>
    /// <param name="id">Employee group ID</param>
    /// <returns>List of group members</returns>
    [HttpGet("{id}/members")]
    public async Task<ActionResult<List<UserGroupDto>>> GetGroupMembers(int id)
    {
        return await ExecuteAsync(() => _groupService.GetGroupMembersAsync(id));
    }

    /// <summary>
    /// Adds a member to an employee group (Admin/Manager only)
    /// </summary>
    /// <param name="id">Employee group ID</param>
    /// <param name="request">Member addition data</param>
    /// <returns>Created group membership</returns>
    [HttpPost("{id}/members")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<UserGroupDto>> AddMember(int id, [FromBody] AddMemberToGroupRequest request)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(() => _groupService.AddMemberAsync(id, request));
    }

    /// <summary>
    /// Removes a member from an employee group (Admin/Manager only)
    /// </summary>
    /// <param name="id">Employee group ID</param>
    /// <param name="userId">User ID to remove</param>
    /// <returns>No content on success</returns>
    [HttpDelete("{id}/members/{userId}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> RemoveMember(int id, int userId)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(async () =>
        {
            var result = await _groupService.RemoveMemberAsync(id, userId);
            if (!result)
                throw new KeyNotFoundException($"Member {userId} not found in group {id}");
            return NoContent();
        }, true);
    }
}
