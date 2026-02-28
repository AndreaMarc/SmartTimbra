namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Training course definition
/// </summary>
public class Course
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string Category { get; set; } = string.Empty; // Technical, Safety, Soft Skills, Compliance, etc.
    public string? Provider { get; set; } // Internal, External provider name
    public string DeliveryMethod { get; set; } = "Classroom"; // Classroom, Online, Blended, On-the-job

    // Duration and scheduling
    public decimal DurationHours { get; set; }
    public int? MaxParticipants { get; set; }
    public bool IsRecurring { get; set; } = false;
    public int? RecurrenceMonths { get; set; } // Renewal period in months

    // Cost
    public decimal? CostPerParticipant { get; set; }
    public string? Currency { get; set; } = "EUR";

    // Requirements
    public string? Prerequisites { get; set; }
    public bool IsMandatory { get; set; } = false;
    public string? TargetAudience { get; set; }

    // Certification
    public bool ProvidesCertification { get; set; } = false;
    public int? CertificateValidityMonths { get; set; }

    // Status
    public bool IsActive { get; set; } = true;

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CreatedByUserId { get; set; }

    // Navigation
    public ICollection<Training> Trainings { get; set; } = new List<Training>();
    public ICollection<CourseSkill> CourseSkills { get; set; } = new List<CourseSkill>();
}
