namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Training session - specific instance of a course
/// </summary>
public class Training
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;

    public string Title { get; set; } = string.Empty; // Override course name if needed
    public string? Description { get; set; }

    // Scheduling
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Location { get; set; }
    public string? OnlineLink { get; set; }

    // Instructor
    public string? InstructorName { get; set; }
    public string? InstructorEmail { get; set; }

    // Enrollment
    public int? MaxParticipants { get; set; }
    public int EnrolledCount { get; set; } = 0;
    public DateTime? EnrollmentDeadline { get; set; }

    // Status
    public string Status { get; set; } = "Planned"; // Planned, InProgress, Completed, Cancelled
    public decimal? CompletionRate { get; set; }

    // Cost
    public decimal? TotalCost { get; set; }

    // Evaluation
    public decimal? AverageRating { get; set; }
    public string? Feedback { get; set; }

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CreatedByUserId { get; set; }

    // Navigation
    public ICollection<TrainingParticipant> Participants { get; set; } = new List<TrainingParticipant>();
}
