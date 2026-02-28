using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class EmployeeGroupService
{
    private readonly ApplicationDbContext _context;

    public EmployeeGroupService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmployeeGroupDto>> GetAllGroupsAsync(bool includeInactive = false)
    {
        var query = _context.EmployeeGroups
            .Include(g => g.GroupLeader)
            .Include(g => g.DefaultSite)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(g => g.IsActive);

        var groups = await query
            .OrderBy(g => g.Name)
            .ToListAsync();

        var groupDtos = new List<EmployeeGroupDto>();

        foreach (var group in groups)
        {
            var memberCount = await _context.UserGroups
                .CountAsync(ug => ug.EmployeeGroupId == group.Id);

            groupDtos.Add(MapToDto(group, memberCount));
        }

        return groupDtos;
    }

    public async Task<EmployeeGroupDto?> GetGroupByIdAsync(int id, bool includeMembers = false)
    {
        var group = await _context.EmployeeGroups
            .Include(g => g.GroupLeader)
            .Include(g => g.DefaultSite)
            .FirstOrDefaultAsync(g => g.Id == id);

        if (group == null)
            return null;

        var memberCount = await _context.UserGroups
            .CountAsync(ug => ug.EmployeeGroupId == id);

        var dto = MapToDto(group, memberCount);

        if (includeMembers)
        {
            dto.Members = await GetGroupMembersAsync(id);
        }

        return dto;
    }

    public async Task<EmployeeGroupDto> CreateGroupAsync(CreateEmployeeGroupRequest request)
    {
        // Validate unique name
        if (await _context.EmployeeGroups.AnyAsync(g => g.Name == request.Name))
            throw new Exception($"Group with name '{request.Name}' already exists");

        // Validate group leader if provided
        if (request.GroupLeaderId.HasValue)
        {
            var leader = await _context.Users.FindAsync(request.GroupLeaderId.Value);
            if (leader == null)
                throw new Exception("Group leader not found");
        }

        // Validate default site if provided
        if (request.DefaultSiteId.HasValue)
        {
            var site = await _context.Sites.FindAsync(request.DefaultSiteId.Value);
            if (site == null)
                throw new Exception("Default site not found");
        }

        var group = new EmployeeGroup
        {
            Name = request.Name,
            Description = request.Description,
            GroupLeaderId = request.GroupLeaderId,
            DefaultSiteId = request.DefaultSiteId,
            Color = request.Color,
            IsActive = true
        };

        _context.EmployeeGroups.Add(group);
        await _context.SaveChangesAsync();

        return (await GetGroupByIdAsync(group.Id))!;
    }

    public async Task<EmployeeGroupDto> UpdateGroupAsync(int id, UpdateEmployeeGroupRequest request)
    {
        var group = await _context.EmployeeGroups.FindAsync(id);
        if (group == null)
            throw new Exception("Group not found");

        // Validate unique name if changed
        if (!string.IsNullOrEmpty(request.Name) && request.Name != group.Name)
        {
            if (await _context.EmployeeGroups.AnyAsync(g => g.Name == request.Name && g.Id != id))
                throw new Exception($"Group with name '{request.Name}' already exists");
            group.Name = request.Name;
        }

        if (request.Description != null)
            group.Description = request.Description;

        if (request.GroupLeaderId.HasValue)
        {
            var leader = await _context.Users.FindAsync(request.GroupLeaderId.Value);
            if (leader == null)
                throw new Exception("Group leader not found");
            group.GroupLeaderId = request.GroupLeaderId;
        }

        if (request.DefaultSiteId.HasValue)
        {
            var site = await _context.Sites.FindAsync(request.DefaultSiteId.Value);
            if (site == null)
                throw new Exception("Default site not found");
            group.DefaultSiteId = request.DefaultSiteId;
        }

        if (!string.IsNullOrEmpty(request.Color))
            group.Color = request.Color;

        if (request.IsActive.HasValue)
            group.IsActive = request.IsActive.Value;

        await _context.SaveChangesAsync();

        return (await GetGroupByIdAsync(id))!;
    }

    public async Task<bool> DeleteGroupAsync(int id)
    {
        var group = await _context.EmployeeGroups.FindAsync(id);
        if (group == null)
            return false;

        // Check if group has members
        var hasMembers = await _context.UserGroups.AnyAsync(ug => ug.EmployeeGroupId == id);
        if (hasMembers)
            throw new Exception("Cannot delete group with members. Remove members first.");

        _context.EmployeeGroups.Remove(group);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<UserGroupDto>> GetGroupMembersAsync(int groupId)
    {
        var members = await _context.UserGroups
            .Include(ug => ug.User)
            .ThenInclude(u => u.Department)
            .Include(ug => ug.EmployeeGroup)
            .Where(ug => ug.EmployeeGroupId == groupId)
            .OrderBy(ug => ug.User.FullName)
            .ToListAsync();

        return members.Select(MapUserGroupToDto).ToList();
    }

    public async Task<UserGroupDto> AddMemberAsync(int groupId, AddMemberToGroupRequest request)
    {
        var group = await _context.EmployeeGroups.FindAsync(groupId);
        if (group == null)
            throw new Exception("Group not found");

        var user = await _context.Users.FindAsync(request.UserId);
        if (user == null)
            throw new Exception("User not found");

        // Check if already member
        var existingMembership = await _context.UserGroups
            .FirstOrDefaultAsync(ug => ug.UserId == request.UserId && ug.EmployeeGroupId == groupId);

        if (existingMembership != null)
            throw new Exception("User is already a member of this group");

        var userGroup = new UserGroup
        {
            UserId = request.UserId,
            EmployeeGroupId = groupId,
            RoleInGroup = request.RoleInGroup,
            JoinedAt = DateTime.UtcNow
        };

        _context.UserGroups.Add(userGroup);
        await _context.SaveChangesAsync();

        // Reload with includes
        var added = await _context.UserGroups
            .Include(ug => ug.User)
            .ThenInclude(u => u.Department)
            .Include(ug => ug.EmployeeGroup)
            .FirstAsync(ug => ug.Id == userGroup.Id);

        return MapUserGroupToDto(added);
    }

    public async Task<bool> RemoveMemberAsync(int groupId, int userId)
    {
        var userGroup = await _context.UserGroups
            .FirstOrDefaultAsync(ug => ug.EmployeeGroupId == groupId && ug.UserId == userId);

        if (userGroup == null)
            return false;

        _context.UserGroups.Remove(userGroup);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<EmployeeGroupDto>> GetUserGroupsAsync(int userId)
    {
        var userGroups = await _context.UserGroups
            .Include(ug => ug.EmployeeGroup)
            .ThenInclude(g => g.GroupLeader)
            .Include(ug => ug.EmployeeGroup)
            .ThenInclude(g => g.DefaultSite)
            .Where(ug => ug.UserId == userId)
            .ToListAsync();

        var groupDtos = new List<EmployeeGroupDto>();

        foreach (var ug in userGroups)
        {
            var memberCount = await _context.UserGroups
                .CountAsync(x => x.EmployeeGroupId == ug.EmployeeGroupId);

            groupDtos.Add(MapToDto(ug.EmployeeGroup, memberCount));
        }

        return groupDtos;
    }

    private EmployeeGroupDto MapToDto(EmployeeGroup group, int memberCount)
    {
        return new EmployeeGroupDto
        {
            Id = group.Id,
            Name = group.Name,
            Description = group.Description,
            GroupLeaderId = group.GroupLeaderId,
            GroupLeaderName = group.GroupLeader?.FullName,
            DefaultSiteId = group.DefaultSiteId,
            DefaultSiteName = group.DefaultSite?.Name,
            Color = group.Color,
            IsActive = group.IsActive,
            MemberCount = memberCount
        };
    }

    private UserGroupDto MapUserGroupToDto(UserGroup userGroup)
    {
        return new UserGroupDto
        {
            Id = userGroup.Id,
            UserId = userGroup.UserId,
            UserFullName = userGroup.User.FullName,
            UserRole = userGroup.User.Role,
            EmployeeGroupId = userGroup.EmployeeGroupId,
            EmployeeGroupName = userGroup.EmployeeGroup.Name,
            JoinedAt = userGroup.JoinedAt,
            RoleInGroup = userGroup.RoleInGroup
        };
    }
}
