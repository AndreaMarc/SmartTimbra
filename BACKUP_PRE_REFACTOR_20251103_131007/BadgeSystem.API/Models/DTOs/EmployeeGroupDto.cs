namespace BadgeSystem.API.Models.DTOs;

public class EmployeeGroupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? GroupLeaderId { get; set; }
    public string? GroupLeaderName { get; set; }
    public int? DefaultSiteId { get; set; }
    public string? DefaultSiteName { get; set; }
    public string Color { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int MemberCount { get; set; }
    public List<UserGroupDto>? Members { get; set; }
}

public class UserGroupDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public int EmployeeGroupId { get; set; }
    public string EmployeeGroupName { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; }
    public string RoleInGroup { get; set; } = string.Empty;
}

public class CreateEmployeeGroupRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? GroupLeaderId { get; set; }
    public int? DefaultSiteId { get; set; }
    public string Color { get; set; } = "#667eea";
}

public class UpdateEmployeeGroupRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int? GroupLeaderId { get; set; }
    public int? DefaultSiteId { get; set; }
    public string? Color { get; set; }
    public bool? IsActive { get; set; }
}

public class AddMemberToGroupRequest
{
    public int UserId { get; set; }
    public string RoleInGroup { get; set; } = "member";
}
