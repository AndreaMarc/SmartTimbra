using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

/// <summary>
/// Service for Training and Skills Management
/// Handles courses, training sessions, skills, and competency tracking
/// </summary>
public class TrainingService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<TrainingService> _logger;

    public TrainingService(ApplicationDbContext context, ILogger<TrainingService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ============ Courses ============

    public async Task<List<CourseDto>> GetAllCoursesAsync(bool includeInactive = false)
    {
        var query = _context.Courses
            .Include(c => c.CourseSkills)
            .ThenInclude(cs => cs.Skill)
            .Include(c => c.Trainings)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        var courses = await query.ToListAsync();

        return courses.Select(c => new CourseDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            Description = c.Description,
            Category = c.Category,
            Provider = c.Provider,
            DeliveryMethod = c.DeliveryMethod,
            DurationHours = c.DurationHours,
            MaxParticipants = c.MaxParticipants,
            IsRecurring = c.IsRecurring,
            RecurrenceMonths = c.RecurrenceMonths,
            CostPerParticipant = c.CostPerParticipant,
            Currency = c.Currency,
            Prerequisites = c.Prerequisites,
            IsMandatory = c.IsMandatory,
            TargetAudience = c.TargetAudience,
            ProvidesCertification = c.ProvidesCertification,
            CertificateValidityMonths = c.CertificateValidityMonths,
            IsActive = c.IsActive,
            CreatedAt = c.CreatedAt,
            Skills = c.CourseSkills.Select(cs => new SkillDto
            {
                Id = cs.Skill.Id,
                Name = cs.Skill.Name,
                Category = cs.Skill.Category,
                Color = cs.Skill.Color
            }).ToList(),
            TotalTrainings = c.Trainings.Count,
            TotalParticipants = c.Trainings.Sum(t => t.EnrolledCount)
        }).ToList();
    }

    public async Task<CourseDto?> GetCourseByIdAsync(int id)
    {
        var course = await _context.Courses
            .Include(c => c.CourseSkills)
            .ThenInclude(cs => cs.Skill)
            .Include(c => c.Trainings)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return null;

        return new CourseDto
        {
            Id = course.Id,
            Code = course.Code,
            Name = course.Name,
            Description = course.Description,
            Category = course.Category,
            Provider = course.Provider,
            DeliveryMethod = course.DeliveryMethod,
            DurationHours = course.DurationHours,
            MaxParticipants = course.MaxParticipants,
            IsRecurring = course.IsRecurring,
            RecurrenceMonths = course.RecurrenceMonths,
            CostPerParticipant = course.CostPerParticipant,
            Currency = course.Currency,
            Prerequisites = course.Prerequisites,
            IsMandatory = course.IsMandatory,
            TargetAudience = course.TargetAudience,
            ProvidesCertification = course.ProvidesCertification,
            CertificateValidityMonths = course.CertificateValidityMonths,
            IsActive = course.IsActive,
            CreatedAt = course.CreatedAt,
            Skills = course.CourseSkills.Select(cs => new SkillDto
            {
                Id = cs.Skill.Id,
                Name = cs.Skill.Name,
                Category = cs.Skill.Category,
                Color = cs.Skill.Color
            }).ToList(),
            TotalTrainings = course.Trainings.Count,
            TotalParticipants = course.Trainings.Sum(t => t.EnrolledCount)
        };
    }

    public async Task<CourseDto> CreateCourseAsync(CreateCourseDto dto, int createdByUserId)
    {
        var course = new Course
        {
            Code = dto.Code,
            Name = dto.Name,
            Description = dto.Description,
            Category = dto.Category,
            Provider = dto.Provider,
            DeliveryMethod = dto.DeliveryMethod,
            DurationHours = dto.DurationHours,
            MaxParticipants = dto.MaxParticipants,
            IsRecurring = dto.IsRecurring,
            RecurrenceMonths = dto.RecurrenceMonths,
            CostPerParticipant = dto.CostPerParticipant,
            Prerequisites = dto.Prerequisites,
            IsMandatory = dto.IsMandatory,
            TargetAudience = dto.TargetAudience,
            ProvidesCertification = dto.ProvidesCertification,
            CertificateValidityMonths = dto.CertificateValidityMonths,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedByUserId = createdByUserId
        };

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        // Add skills
        if (dto.SkillIds != null && dto.SkillIds.Any())
        {
            foreach (var skillId in dto.SkillIds)
            {
                _context.CourseSkills.Add(new CourseSkill
                {
                    CourseId = course.Id,
                    SkillId = skillId
                });
            }
            await _context.SaveChangesAsync();
        }

        return (await GetCourseByIdAsync(course.Id))!;
    }

    public async Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto dto)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return null;

        course.Code = dto.Code;
        course.Name = dto.Name;
        course.Description = dto.Description;
        course.Category = dto.Category;
        course.Provider = dto.Provider;
        course.DeliveryMethod = dto.DeliveryMethod;
        course.DurationHours = dto.DurationHours;
        course.MaxParticipants = dto.MaxParticipants;
        course.IsRecurring = dto.IsRecurring;
        course.RecurrenceMonths = dto.RecurrenceMonths;
        course.CostPerParticipant = dto.CostPerParticipant;
        course.Prerequisites = dto.Prerequisites;
        course.IsMandatory = dto.IsMandatory;
        course.TargetAudience = dto.TargetAudience;
        course.ProvidesCertification = dto.ProvidesCertification;
        course.CertificateValidityMonths = dto.CertificateValidityMonths;
        course.IsActive = dto.IsActive;
        course.UpdatedAt = DateTime.UtcNow;

        // Update skills
        if (dto.SkillIds != null)
        {
            var existing = await _context.CourseSkills.Where(cs => cs.CourseId == id).ToListAsync();
            _context.CourseSkills.RemoveRange(existing);

            foreach (var skillId in dto.SkillIds)
            {
                _context.CourseSkills.Add(new CourseSkill
                {
                    CourseId = id,
                    SkillId = skillId
                });
            }
        }

        await _context.SaveChangesAsync();
        return await GetCourseByIdAsync(id);
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Trainings)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null) return false;

        if (course.Trainings.Any())
            throw new InvalidOperationException("Cannot delete course with existing trainings");

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============ Trainings ============

    public async Task<List<TrainingDto>> GetAllTrainingsAsync(string? status = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _context.Trainings
            .Include(t => t.Course)
            .Include(t => t.Participants)
            .ThenInclude(p => p.User)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        if (fromDate.HasValue)
            query = query.Where(t => t.StartDate >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(t => t.EndDate <= toDate.Value);

        var trainings = await query.OrderBy(t => t.StartDate).ToListAsync();

        return trainings.Select(MapTrainingToDto).ToList();
    }

    public async Task<TrainingDto?> GetTrainingByIdAsync(int id)
    {
        var training = await _context.Trainings
            .Include(t => t.Course)
            .Include(t => t.Participants)
            .ThenInclude(p => p.User)
            .ThenInclude(u => u.Department)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (training == null) return null;
        return MapTrainingToDto(training);
    }

    public async Task<TrainingDto> CreateTrainingAsync(CreateTrainingDto dto, int createdByUserId)
    {
        var course = await _context.Courses.FindAsync(dto.CourseId);
        if (course == null)
            throw new ArgumentException("Course not found");

        var training = new Training
        {
            CourseId = dto.CourseId,
            Title = dto.Title ?? course.Name,
            Description = dto.Description ?? course.Description,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Location = dto.Location,
            OnlineLink = dto.OnlineLink,
            InstructorName = dto.InstructorName,
            InstructorEmail = dto.InstructorEmail,
            MaxParticipants = dto.MaxParticipants ?? course.MaxParticipants,
            EnrollmentDeadline = dto.EnrollmentDeadline,
            TotalCost = dto.TotalCost,
            Status = "Planned",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedByUserId = createdByUserId
        };

        _context.Trainings.Add(training);
        await _context.SaveChangesAsync();

        return (await GetTrainingByIdAsync(training.Id))!;
    }

    public async Task<TrainingDto?> UpdateTrainingAsync(int id, UpdateTrainingDto dto)
    {
        var training = await _context.Trainings.FindAsync(id);
        if (training == null) return null;

        training.Title = dto.Title ?? training.Title;
        training.Description = dto.Description;
        training.StartDate = dto.StartDate;
        training.EndDate = dto.EndDate;
        training.Location = dto.Location;
        training.OnlineLink = dto.OnlineLink;
        training.InstructorName = dto.InstructorName;
        training.InstructorEmail = dto.InstructorEmail;
        training.MaxParticipants = dto.MaxParticipants;
        training.EnrollmentDeadline = dto.EnrollmentDeadline;
        training.TotalCost = dto.TotalCost;
        training.Status = dto.Status;
        training.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetTrainingByIdAsync(id);
    }

    public async Task<bool> DeleteTrainingAsync(int id)
    {
        var training = await _context.Trainings
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (training == null) return false;

        if (training.Participants.Any(p => p.IsCompleted))
            throw new InvalidOperationException("Cannot delete training with completed participants");

        _context.Trainings.Remove(training);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============ Training Participants ============

    public async Task<TrainingParticipantDto> EnrollParticipantAsync(EnrollParticipantDto dto)
    {
        var training = await _context.Trainings
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == dto.TrainingId);

        if (training == null)
            throw new ArgumentException("Training not found");

        if (training.MaxParticipants.HasValue && training.EnrolledCount >= training.MaxParticipants.Value)
            throw new InvalidOperationException("Training is full");

        var existingEnrollment = await _context.TrainingParticipants
            .FirstOrDefaultAsync(p => p.TrainingId == dto.TrainingId && p.UserId == dto.UserId);

        if (existingEnrollment != null)
            throw new InvalidOperationException("User already enrolled");

        var participant = new TrainingParticipant
        {
            TrainingId = dto.TrainingId,
            UserId = dto.UserId,
            EnrolledAt = DateTime.UtcNow,
            EnrollmentStatus = "Enrolled",
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.TrainingParticipants.Add(participant);
        training.EnrolledCount++;
        await _context.SaveChangesAsync();

        return (await GetParticipantByIdAsync(participant.Id))!;
    }

    public async Task<TrainingParticipantDto?> RecordAttendanceAsync(int participantId, RecordAttendanceDto dto)
    {
        var participant = await _context.TrainingParticipants.FindAsync(participantId);
        if (participant == null) return null;

        participant.IsAttended = dto.IsAttended;
        participant.AttendanceDate = dto.IsAttended ? DateTime.UtcNow : null;
        participant.AttendancePercentage = dto.AttendancePercentage;
        participant.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetParticipantByIdAsync(participantId);
    }

    public async Task<TrainingParticipantDto?> RecordCompletionAsync(int participantId, RecordCompletionDto dto)
    {
        var participant = await _context.TrainingParticipants
            .Include(p => p.Training)
            .ThenInclude(t => t.Course)
            .FirstOrDefaultAsync(p => p.Id == participantId);

        if (participant == null) return null;

        participant.IsCompleted = dto.IsCompleted;
        participant.CompletionDate = dto.IsCompleted ? DateTime.UtcNow : null;
        participant.IsPassed = dto.IsPassed;
        participant.Score = dto.Score;
        participant.Grade = dto.Grade;
        participant.UpdatedAt = DateTime.UtcNow;

        if (dto.IssueCertificate && dto.IsPassed && participant.Training.Course.ProvidesCertification)
        {
            participant.CertificateIssued = true;
            participant.CertificateIssuedDate = DateTime.UtcNow;
            participant.CertificateNumber = $"CERT-{participant.TrainingId}-{participant.UserId}-{DateTime.UtcNow:yyyyMMdd}";

            if (participant.Training.Course.CertificateValidityMonths.HasValue)
            {
                participant.CertificateExpiryDate = DateTime.UtcNow.AddMonths(
                    participant.Training.Course.CertificateValidityMonths.Value);
            }
        }

        await _context.SaveChangesAsync();
        return await GetParticipantByIdAsync(participantId);
    }

    public async Task<TrainingParticipantDto?> RateTrainingAsync(int participantId, RateTrainingDto dto)
    {
        var participant = await _context.TrainingParticipants.FindAsync(participantId);
        if (participant == null) return null;

        participant.Rating = dto.Rating;
        participant.Feedback = dto.Feedback;
        participant.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Update training average rating
        var training = await _context.Trainings
            .Include(t => t.Participants)
            .FirstOrDefaultAsync(t => t.Id == participant.TrainingId);

        if (training != null)
        {
            var ratings = training.Participants.Where(p => p.Rating.HasValue).Select(p => p.Rating!.Value).ToList();
            training.AverageRating = ratings.Any() ? ratings.Average() : null;
            await _context.SaveChangesAsync();
        }

        return await GetParticipantByIdAsync(participantId);
    }

    private async Task<TrainingParticipantDto?> GetParticipantByIdAsync(int id)
    {
        var participant = await _context.TrainingParticipants
            .Include(p => p.User)
            .ThenInclude(u => u.Department)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (participant == null) return null;

        return new TrainingParticipantDto
        {
            Id = participant.Id,
            TrainingId = participant.TrainingId,
            UserId = participant.UserId,
            EmployeeName = $"{participant.User.FirstName} {participant.User.LastName}",
            Department = participant.User.Department?.Name ?? "N/A",
            EnrolledAt = participant.EnrolledAt,
            EnrollmentStatus = participant.EnrollmentStatus,
            IsAttended = participant.IsAttended,
            AttendanceDate = participant.AttendanceDate,
            AttendancePercentage = participant.AttendancePercentage,
            IsCompleted = participant.IsCompleted,
            CompletionDate = participant.CompletionDate,
            IsPassed = participant.IsPassed,
            Score = participant.Score,
            Grade = participant.Grade,
            CertificateIssued = participant.CertificateIssued,
            CertificateIssuedDate = participant.CertificateIssuedDate,
            CertificateExpiryDate = participant.CertificateExpiryDate,
            CertificateNumber = participant.CertificateNumber,
            Rating = participant.Rating,
            Feedback = participant.Feedback,
            CostCharged = participant.CostCharged
        };
    }

    // ============ Skills ============

    public async Task<List<SkillDto>> GetAllSkillsAsync(bool includeInactive = false)
    {
        var query = _context.Skills
            .Include(s => s.EmployeeSkills)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(s => s.IsActive);

        var skills = await query.ToListAsync();

        return skills.Select(s => new SkillDto
        {
            Id = s.Id,
            Name = s.Name,
            Description = s.Description,
            Category = s.Category,
            SubCategory = s.SubCategory,
            Icon = s.Icon,
            Color = s.Color,
            RequiresCertification = s.RequiresCertification,
            IsVerifiable = s.IsVerifiable,
            IsActive = s.IsActive,
            EmployeeCount = s.EmployeeSkills.Count(es => es.IsActive)
        }).ToList();
    }

    public async Task<SkillDto?> GetSkillByIdAsync(int id)
    {
        var skill = await _context.Skills
            .Include(s => s.EmployeeSkills)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (skill == null) return null;

        return new SkillDto
        {
            Id = skill.Id,
            Name = skill.Name,
            Description = skill.Description,
            Category = skill.Category,
            SubCategory = skill.SubCategory,
            Icon = skill.Icon,
            Color = skill.Color,
            RequiresCertification = skill.RequiresCertification,
            IsVerifiable = skill.IsVerifiable,
            IsActive = skill.IsActive,
            EmployeeCount = skill.EmployeeSkills.Count(es => es.IsActive)
        };
    }

    public async Task<SkillDto> CreateSkillAsync(CreateSkillDto dto)
    {
        var skill = new Skill
        {
            Name = dto.Name,
            Description = dto.Description,
            Category = dto.Category,
            SubCategory = dto.SubCategory,
            Icon = dto.Icon,
            Color = dto.Color,
            RequiresCertification = dto.RequiresCertification,
            IsVerifiable = dto.IsVerifiable,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Skills.Add(skill);
        await _context.SaveChangesAsync();

        return (await GetSkillByIdAsync(skill.Id))!;
    }

    // ============ Dashboard ============

    public async Task<TrainingDashboardDto> GetDashboardAsync()
    {
        var today = DateTime.Today;
        var yearStart = new DateTime(today.Year, 1, 1);

        var totalCourses = await _context.Courses.CountAsync();
        var activeCourses = await _context.Courses.CountAsync(c => c.IsActive);

        var upcomingTrainings = await _context.Trainings
            .Where(t => t.StartDate > today && t.Status == "Planned")
            .CountAsync();

        var ongoingTrainings = await _context.Trainings
            .Where(t => t.StartDate <= today && t.EndDate >= today && t.Status == "InProgress")
            .CountAsync();

        var completedThisYear = await _context.Trainings
            .Where(t => t.Status == "Completed" && t.EndDate >= yearStart)
            .CountAsync();

        var participantsThisYear = await _context.TrainingParticipants
            .Where(p => p.Training.StartDate >= yearStart)
            .CountAsync();

        var totalCost = await _context.Trainings
            .Where(t => t.StartDate >= yearStart && t.TotalCost.HasValue)
            .SumAsync(t => t.TotalCost!.Value);

        var avgRating = await _context.Trainings
            .Where(t => t.AverageRating.HasValue)
            .AverageAsync(t => t.AverageRating) ?? 0;

        var certificatesIssued = await _context.TrainingParticipants
            .Where(p => p.CertificateIssued && p.CertificateIssuedDate >= yearStart)
            .CountAsync();

        return new TrainingDashboardDto
        {
            TotalCourses = totalCourses,
            ActiveCourses = activeCourses,
            UpcomingTrainings = upcomingTrainings,
            OngoingTrainings = ongoingTrainings,
            CompletedTrainingsThisYear = completedThisYear,
            TotalParticipantsThisYear = participantsThisYear,
            TotalTrainingCostThisYear = Math.Round(totalCost, 2),
            AverageTrainingRating = Math.Round(avgRating, 2),
            CertificatesIssuedThisYear = certificatesIssued,
            ExpiringCertificatesCount = 0 // TODO
        };
    }

    // ============ Utilities ============

    private TrainingDto MapTrainingToDto(Training training)
    {
        var availableSeats = training.MaxParticipants.HasValue
            ? training.MaxParticipants.Value - training.EnrolledCount
            : int.MaxValue;

        var isEnrollmentOpen = training.Status == "Planned" &&
                               (!training.EnrollmentDeadline.HasValue || training.EnrollmentDeadline.Value > DateTime.Today) &&
                               availableSeats > 0;

        return new TrainingDto
        {
            Id = training.Id,
            CourseId = training.CourseId,
            CourseCode = training.Course.Code,
            CourseName = training.Course.Name,
            Title = training.Title,
            Description = training.Description,
            StartDate = training.StartDate,
            EndDate = training.EndDate,
            Location = training.Location,
            OnlineLink = training.OnlineLink,
            InstructorName = training.InstructorName,
            InstructorEmail = training.InstructorEmail,
            MaxParticipants = training.MaxParticipants,
            EnrolledCount = training.EnrolledCount,
            EnrollmentDeadline = training.EnrollmentDeadline,
            Status = training.Status,
            CompletionRate = training.CompletionRate,
            TotalCost = training.TotalCost,
            AverageRating = training.AverageRating,
            CreatedAt = training.CreatedAt,
            AvailableSeats = availableSeats,
            IsEnrollmentOpen = isEnrollmentOpen,
            Participants = training.Participants.Select(p => new TrainingParticipantDto
            {
                Id = p.Id,
                UserId = p.UserId,
                EmployeeName = $"{p.User.FirstName} {p.User.LastName}",
                Department = p.User.Department?.Name ?? "N/A",
                EnrollmentStatus = p.EnrollmentStatus,
                IsCompleted = p.IsCompleted
            }).ToList()
        };
    }
}
