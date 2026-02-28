namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Employee participation in a training session
/// </summary>
public class TrainingParticipant
{
    public int Id { get; set; }

    public int TrainingId { get; set; }
    public Training Training { get; set; } = null!;

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    // Enrollment
    public DateTime EnrolledAt { get; set; }
    public string EnrollmentStatus { get; set; } = "Enrolled"; // Enrolled, Waitlisted, Confirmed, Cancelled

    // Attendance
    public bool IsAttended { get; set; } = false;
    public DateTime? AttendanceDate { get; set; }
    public decimal? AttendancePercentage { get; set; }

    // Completion
    public bool IsCompleted { get; set; } = false;
    public DateTime? CompletionDate { get; set; }
    public bool IsPassed { get; set; } = false;
    public decimal? Score { get; set; }
    public string? Grade { get; set; }

    // Certification
    public bool CertificateIssued { get; set; } = false;
    public DateTime? CertificateIssuedDate { get; set; }
    public DateTime? CertificateExpiryDate { get; set; }
    public string? CertificateNumber { get; set; }

    // Evaluation
    public decimal? Rating { get; set; } // 1-5 stars
    public string? Feedback { get; set; }

    // Cost
    public decimal? CostCharged { get; set; }

    // Notes
    public string? Notes { get; set; }

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
