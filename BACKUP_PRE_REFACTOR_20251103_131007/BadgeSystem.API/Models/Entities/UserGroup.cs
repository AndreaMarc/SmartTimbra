namespace BadgeSystem.API.Models.Entities;

public class UserGroup
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int EmployeeGroupId { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
    public string RoleInGroup { get; set; } = "member"; // "member", "leader", "assistant"

    // Navigation properties
    public User User { get; set; } = null!;
    public EmployeeGroup EmployeeGroup { get; set; } = null!;
}
