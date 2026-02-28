namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Skill definition for competency tracking
/// </summary>
public class Skill
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string Category { get; set; } = string.Empty; // Technical, Language, Soft Skills, Leadership, etc.
    public string? SubCategory { get; set; }

    // Skill details
    public string? Icon { get; set; }
    public string Color { get; set; } = "#3b82f6";

    // Validation
    public bool RequiresCertification { get; set; } = false;
    public bool IsVerifiable { get; set; } = false;

    // Status
    public bool IsActive { get; set; } = true;

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public ICollection<EmployeeSkill> EmployeeSkills { get; set; } = new List<EmployeeSkill>();
    public ICollection<CourseSkill> CourseSkills { get; set; } = new List<CourseSkill>();
}
