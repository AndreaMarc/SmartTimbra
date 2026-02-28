namespace BadgeSystem.API.Models.DTOs;

/// <summary>
/// DTOs for Training and Skills Module
/// </summary>

// ============ Course DTOs ============

public class CourseDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Provider { get; set; }
    public string DeliveryMethod { get; set; } = string.Empty;
    public decimal DurationHours { get; set; }
    public int? MaxParticipants { get; set; }
    public bool IsRecurring { get; set; }
    public int? RecurrenceMonths { get; set; }
    public decimal? CostPerParticipant { get; set; }
    public string? Currency { get; set; }
    public string? Prerequisites { get; set; }
    public bool IsMandatory { get; set; }
    public string? TargetAudience { get; set; }
    public bool ProvidesCertification { get; set; }
    public int? CertificateValidityMonths { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<SkillDto> Skills { get; set; } = new();
    public int TotalTrainings { get; set; }
    public int TotalParticipants { get; set; }
}

public class CreateCourseDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? Provider { get; set; }
    public string DeliveryMethod { get; set; } = "Classroom";
    public decimal DurationHours { get; set; }
    public int? MaxParticipants { get; set; }
    public bool IsRecurring { get; set; } = false;
    public int? RecurrenceMonths { get; set; }
    public decimal? CostPerParticipant { get; set; }
    public string? Prerequisites { get; set; }
    public bool IsMandatory { get; set; } = false;
    public string? TargetAudience { get; set; }
    public bool ProvidesCertification { get; set; } = false;
    public int? CertificateValidityMonths { get; set; }
    public List<int>? SkillIds { get; set; }
}

public class UpdateCourseDto : CreateCourseDto
{
    public bool IsActive { get; set; } = true;
}

// ============ Training DTOs ============

public class TrainingDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = string.Empty;
    public string CourseName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Location { get; set; }
    public string? OnlineLink { get; set; }
    public string? InstructorName { get; set; }
    public string? InstructorEmail { get; set; }
    public int? MaxParticipants { get; set; }
    public int EnrolledCount { get; set; }
    public DateTime? EnrollmentDeadline { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal? CompletionRate { get; set; }
    public decimal? TotalCost { get; set; }
    public decimal? AverageRating { get; set; }
    public DateTime CreatedAt { get; set; }
    public int AvailableSeats { get; set; }
    public bool IsEnrollmentOpen { get; set; }
    public List<TrainingParticipantDto> Participants { get; set; } = new();
}

public class CreateTrainingDto
{
    public int CourseId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Location { get; set; }
    public string? OnlineLink { get; set; }
    public string? InstructorName { get; set; }
    public string? InstructorEmail { get; set; }
    public int? MaxParticipants { get; set; }
    public DateTime? EnrollmentDeadline { get; set; }
    public decimal? TotalCost { get; set; }
}

public class UpdateTrainingDto : CreateTrainingDto
{
    public string Status { get; set; } = "Planned";
}

// ============ Training Participant DTOs ============

public class TrainingParticipantDto
{
    public int Id { get; set; }
    public int TrainingId { get; set; }
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public DateTime EnrolledAt { get; set; }
    public string EnrollmentStatus { get; set; } = string.Empty;
    public bool IsAttended { get; set; }
    public DateTime? AttendanceDate { get; set; }
    public decimal? AttendancePercentage { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletionDate { get; set; }
    public bool IsPassed { get; set; }
    public decimal? Score { get; set; }
    public string? Grade { get; set; }
    public bool CertificateIssued { get; set; }
    public DateTime? CertificateIssuedDate { get; set; }
    public DateTime? CertificateExpiryDate { get; set; }
    public string? CertificateNumber { get; set; }
    public decimal? Rating { get; set; }
    public string? Feedback { get; set; }
    public decimal? CostCharged { get; set; }
}

public class EnrollParticipantDto
{
    public int TrainingId { get; set; }
    public int UserId { get; set; }
    public string? Notes { get; set; }
}

public class RecordAttendanceDto
{
    public bool IsAttended { get; set; }
    public decimal? AttendancePercentage { get; set; }
}

public class RecordCompletionDto
{
    public bool IsCompleted { get; set; }
    public bool IsPassed { get; set; }
    public decimal? Score { get; set; }
    public string? Grade { get; set; }
    public bool IssueCertificate { get; set; } = false;
}

public class RateTrainingDto
{
    public decimal Rating { get; set; } // 1-5
    public string? Feedback { get; set; }
}

// ============ Skill DTOs ============

public class SkillDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? SubCategory { get; set; }
    public string? Icon { get; set; }
    public string Color { get; set; } = string.Empty;
    public bool RequiresCertification { get; set; }
    public bool IsVerifiable { get; set; }
    public bool IsActive { get; set; }
    public int EmployeeCount { get; set; }
}

public class CreateSkillDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public string? SubCategory { get; set; }
    public string? Icon { get; set; }
    public string Color { get; set; } = "#3b82f6";
    public bool RequiresCertification { get; set; } = false;
    public bool IsVerifiable { get; set; } = false;
}

public class UpdateSkillDto : CreateSkillDto
{
    public bool IsActive { get; set; } = true;
}

// ============ Employee Skill DTOs ============

public class EmployeeSkillDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int SkillId { get; set; }
    public string SkillName { get; set; } = string.Empty;
    public string SkillCategory { get; set; } = string.Empty;
    public string ProficiencyLevel { get; set; } = string.Empty;
    public decimal? ProficiencyScore { get; set; }
    public DateTime AcquiredDate { get; set; }
    public string AcquisitionMethod { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    public int? VerifiedByUserId { get; set; }
    public string? VerifiedByName { get; set; }
    public DateTime? VerifiedAt { get; set; }
    public string? CertificationNumber { get; set; }
    public DateTime? CertificationDate { get; set; }
    public DateTime? CertificationExpiryDate { get; set; }
    public DateTime? LastUsedDate { get; set; }
    public int? YearsOfExperience { get; set; }
    public decimal? SelfRating { get; set; }
    public bool IsActive { get; set; }
    public bool IsCertificationExpired { get; set; }
    public bool IsCertificationExpiringSoon { get; set; }
}

public class CreateEmployeeSkillDto
{
    public int UserId { get; set; }
    public int SkillId { get; set; }
    public string ProficiencyLevel { get; set; } = "Beginner";
    public decimal? ProficiencyScore { get; set; }
    public DateTime AcquiredDate { get; set; }
    public string AcquisitionMethod { get; set; } = "Training";
    public string? CertificationNumber { get; set; }
    public DateTime? CertificationDate { get; set; }
    public DateTime? CertificationExpiryDate { get; set; }
    public int? YearsOfExperience { get; set; }
    public decimal? SelfRating { get; set; }
    public string? Notes { get; set; }
}

public class UpdateEmployeeSkillDto : CreateEmployeeSkillDto
{
    public bool IsActive { get; set; } = true;
}

public class VerifySkillDto
{
    public bool IsVerified { get; set; }
    public string? Notes { get; set; }
}

// ============ Dashboard and Reports ============

public class TrainingDashboardDto
{
    public int TotalCourses { get; set; }
    public int ActiveCourses { get; set; }
    public int UpcomingTrainings { get; set; }
    public int OngoingTrainings { get; set; }
    public int CompletedTrainingsThisYear { get; set; }
    public int TotalParticipantsThisYear { get; set; }
    public decimal TotalTrainingCostThisYear { get; set; }
    public decimal AverageTrainingRating { get; set; }
    public int CertificatesIssuedThisYear { get; set; }
    public int ExpiringCertificatesCount { get; set; }

    public List<TrainingDto> UpcomingTrainingsList { get; set; } = new();
    public List<EmployeeSkillDto> ExpiringCertifications { get; set; } = new();
    public List<TrainingCategoryStatsDto> CategoryStats { get; set; } = new();
    public List<EmployeeTrainingStatsDto> TopEmployees { get; set; } = new();
}

public class TrainingCategoryStatsDto
{
    public string Category { get; set; } = string.Empty;
    public int TrainingCount { get; set; }
    public int ParticipantCount { get; set; }
    public decimal TotalHours { get; set; }
    public decimal TotalCost { get; set; }
}

public class EmployeeTrainingStatsDto
{
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int CompletedTrainings { get; set; }
    public decimal TotalTrainingHours { get; set; }
    public int SkillsAcquired { get; set; }
    public int CertificatesEarned { get; set; }
}

// ============ Skills Matrix ============

public class SkillsMatrixDto
{
    public List<SkillCategoryDto> Categories { get; set; } = new();
    public List<EmployeeSkillMatrixDto> Employees { get; set; } = new();
}

public class SkillCategoryDto
{
    public string Category { get; set; } = string.Empty;
    public List<SkillDto> Skills { get; set; } = new();
}

public class EmployeeSkillMatrixDto
{
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public Dictionary<int, string> SkillProficiencies { get; set; } = new(); // SkillId -> ProficiencyLevel
}

// ============ Training Calendar ============

public class TrainingCalendarEventDto
{
    public int TrainingId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Location { get; set; }
    public string Status { get; set; } = string.Empty;
    public int EnrolledCount { get; set; }
    public int? MaxParticipants { get; set; }
    public string Color { get; set; } = "#3b82f6";
}
