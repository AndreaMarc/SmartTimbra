namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Skills taught/acquired through a course
/// </summary>
public class CourseSkill
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;

    public string TargetProficiencyLevel { get; set; } = "Intermediate";
    public int DisplayOrder { get; set; } = 0;
}
