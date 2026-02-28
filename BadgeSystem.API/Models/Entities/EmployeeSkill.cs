namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Employee skill assignment with proficiency level
/// </summary>
public class EmployeeSkill
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;

    // Proficiency
    public string ProficiencyLevel { get; set; } = "Beginner"; // Beginner, Intermediate, Advanced, Expert
    public decimal? ProficiencyScore { get; set; } // 0-100

    // Acquisition
    public DateTime AcquiredDate { get; set; }
    public string AcquisitionMethod { get; set; } = "Training"; // Training, Self-taught, Experience, Certification

    // Validation
    public bool IsVerified { get; set; } = false;
    public int? VerifiedByUserId { get; set; }
    public DateTime? VerifiedAt { get; set; }

    // Certification
    public string? CertificationNumber { get; set; }
    public DateTime? CertificationDate { get; set; }
    public DateTime? CertificationExpiryDate { get; set; }

    // Related training
    public int? TrainingParticipantId { get; set; }
    public TrainingParticipant? TrainingParticipant { get; set; }

    // Usage tracking
    public DateTime? LastUsedDate { get; set; }
    public int? YearsOfExperience { get; set; }

    // Self-assessment
    public decimal? SelfRating { get; set; } // 1-5
    public string? Notes { get; set; }

    // Status
    public bool IsActive { get; set; } = true;

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
