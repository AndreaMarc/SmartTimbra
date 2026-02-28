namespace BadgeSystem.API.Models.Entities;

public class EmployeeGroup
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? GroupLeaderId { get; set; }
    public int? DefaultSiteId { get; set; }
    public string Color { get; set; } = "#667eea";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User? GroupLeader { get; set; }
    public Site? DefaultSite { get; set; }
    public ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
}
