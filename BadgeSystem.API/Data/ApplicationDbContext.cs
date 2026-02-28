using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<PhysicalBadge> PhysicalBadges { get; set; }
    public DbSet<TimeEntry> TimeEntries { get; set; }
    public DbSet<WorkSession> WorkSessions { get; set; }

    // HR Module DbSets
    public DbSet<HRSettings> HRSettings { get; set; }
    public DbSet<WorkSchedule> WorkSchedules { get; set; }
    public DbSet<WorkScheduleRule> WorkScheduleRules { get; set; }
    public DbSet<Site> Sites { get; set; }
    public DbSet<EmployeeGroup> EmployeeGroups { get; set; }
    public DbSet<UserGroup> UserGroups { get; set; }
    public DbSet<UserSite> UserSites { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<VehicleAssignment> VehicleAssignments { get; set; }
    public DbSet<OvertimeRecord> OvertimeRecords { get; set; }
    public DbSet<WorkloadAlert> WorkloadAlerts { get; set; }

    // PPE and Certification DbSets
    public DbSet<PPEType> PPETypes { get; set; }
    public DbSet<PPEItem> PPEItems { get; set; }
    public DbSet<PPEAssignment> PPEAssignments { get; set; }
    public DbSet<PPERequest> PPERequests { get; set; }
    public DbSet<PPEInventory> PPEInventories { get; set; }
    public DbSet<PPENotification> PPENotifications { get; set; }
    public DbSet<UserSize> UserSizes { get; set; }
    public DbSet<CertificationType> CertificationTypes { get; set; }
    public DbSet<EmployeeCertification> EmployeeCertifications { get; set; }

    // Leave Management DbSets
    public DbSet<LeaveType> LeaveTypes { get; set; }
    public DbSet<LeaveBalance> LeaveBalances { get; set; }
    public DbSet<LeaveRequest> LeaveRequests { get; set; }
    public DbSet<PublicHoliday> PublicHolidays { get; set; }

    // Project Management DbSets
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectAssignment> ProjectAssignments { get; set; }
    public DbSet<ProjectTimeEntry> ProjectTimeEntries { get; set; }
    public DbSet<ProjectTask> ProjectTasks { get; set; }

    // Document Management DbSets
    public DbSet<DocumentCategory> DocumentCategories { get; set; }
    public DbSet<EmployeeDocument> EmployeeDocuments { get; set; }

    // Training and Skills DbSets
    public DbSet<Course> Courses { get; set; }
    public DbSet<Training> Trainings { get; set; }
    public DbSet<TrainingParticipant> TrainingParticipants { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<EmployeeSkill> EmployeeSkills { get; set; }
    public DbSet<CourseSkill> CourseSkills { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.BadgeCode).IsUnique();

            entity.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Department configuration
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasOne(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // PhysicalBadge configuration
        modelBuilder.Entity<PhysicalBadge>(entity =>
        {
            entity.HasIndex(e => e.BadgeCode).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(u => u.PhysicalBadges)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // TimeEntry configuration
        modelBuilder.Entity<TimeEntry>(entity =>
        {
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => new { e.UserId, e.Timestamp });

            entity.HasOne(e => e.User)
                .WithMany(u => u.TimeEntries)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // WorkSession configuration
        modelBuilder.Entity<WorkSession>(entity =>
        {
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => new { e.UserId, e.Date });

            entity.HasOne(e => e.User)
                .WithMany(u => u.WorkSessions)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // HR Module Configurations

        // WorkSchedule configuration
        modelBuilder.Entity<WorkSchedule>(entity =>
        {
            entity.HasIndex(e => new { e.UserId, e.IsActive });
            entity.HasIndex(e => new { e.EffectiveFrom, e.EffectiveTo });

            entity.HasOne(e => e.User)
                .WithMany(u => u.WorkSchedules)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // WorkScheduleRule configuration
        modelBuilder.Entity<WorkScheduleRule>(entity =>
        {
            entity.HasIndex(e => e.WorkScheduleId);
            entity.HasIndex(e => new { e.WorkScheduleId, e.DayOfWeek }).IsUnique();

            entity.HasOne(e => e.WorkSchedule)
                .WithMany(w => w.Rules)
                .HasForeignKey(e => e.WorkScheduleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Site configuration
        modelBuilder.Entity<Site>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.SiteManagerId);

            entity.HasOne(e => e.SiteManager)
                .WithMany()
                .HasForeignKey(e => e.SiteManagerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // EmployeeGroup configuration
        modelBuilder.Entity<EmployeeGroup>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.GroupLeaderId);

            entity.HasOne(e => e.GroupLeader)
                .WithMany()
                .HasForeignKey(e => e.GroupLeaderId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.DefaultSite)
                .WithMany(s => s.EmployeeGroups)
                .HasForeignKey(e => e.DefaultSiteId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // UserGroup configuration (many-to-many)
        modelBuilder.Entity<UserGroup>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.EmployeeGroupId);
            entity.HasIndex(e => new { e.UserId, e.EmployeeGroupId }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserGroups)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.EmployeeGroup)
                .WithMany(g => g.UserGroups)
                .HasForeignKey(e => e.EmployeeGroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // UserSite configuration
        modelBuilder.Entity<UserSite>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.SiteId);
            entity.HasIndex(e => new { e.UserId, e.IsPrimary });

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserSites)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Site)
                .WithMany(s => s.UserSites)
                .HasForeignKey(e => e.SiteId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Vehicle configuration
        modelBuilder.Entity<Vehicle>(entity =>
        {
            entity.HasIndex(e => e.LicensePlate).IsUnique();
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.CurrentSiteId);
            entity.HasIndex(e => e.IsActive);

            entity.HasOne(e => e.CurrentSite)
                .WithMany(s => s.Vehicles)
                .HasForeignKey(e => e.CurrentSiteId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // VehicleAssignment configuration
        modelBuilder.Entity<VehicleAssignment>(entity =>
        {
            entity.HasIndex(e => e.VehicleId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => new { e.AssignedAt, e.ReturnedAt });

            entity.HasOne(e => e.Vehicle)
                .WithMany(v => v.VehicleAssignments)
                .HasForeignKey(e => e.VehicleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany(u => u.VehicleAssignments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // OvertimeRecord configuration
        modelBuilder.Entity<OvertimeRecord>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => new { e.UserId, e.Date }).IsUnique();
            entity.HasIndex(e => e.OvertimeMinutes);

            entity.HasOne(e => e.User)
                .WithMany(u => u.OvertimeRecords)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.ApprovedBy)
                .WithMany()
                .HasForeignKey(e => e.ApprovedById)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // WorkloadAlert configuration
        modelBuilder.Entity<WorkloadAlert>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => new { e.AlertType, e.Severity });
            entity.HasIndex(e => e.IsAcknowledged);

            entity.HasOne(e => e.User)
                .WithMany(u => u.WorkloadAlerts)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.AcknowledgedBy)
                .WithMany()
                .HasForeignKey(e => e.AcknowledgedById)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // PPE and Certification Configurations

        // PPEType configuration
        modelBuilder.Entity<PPEType>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.IsActive);
        });

        // PPEItem configuration
        modelBuilder.Entity<PPEItem>(entity =>
        {
            entity.HasIndex(e => e.SerialNumber).IsUnique();
            entity.HasIndex(e => e.PPETypeId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ExpiryDate);

            entity.HasOne(e => e.PPEType)
                .WithMany(t => t.Items)
                .HasForeignKey(e => e.PPETypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // PPEAssignment configuration
        modelBuilder.Entity<PPEAssignment>(entity =>
        {
            entity.HasIndex(e => e.PPEItemId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => new { e.AssignedDate, e.ReturnedDate });

            entity.HasOne(e => e.PPEItem)
                .WithMany(i => i.Assignments)
                .HasForeignKey(e => e.PPEItemId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.AssignedBy)
                .WithMany()
                .HasForeignKey(e => e.AssignedById)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // PPERequest configuration
        modelBuilder.Entity<PPERequest>(entity =>
        {
            entity.HasIndex(e => e.TicketNumber).IsUnique();
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.PPETypeId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.RequestDate);

            entity.HasOne(e => e.User)
                .WithMany(u => u.PPERequests)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PPEType)
                .WithMany(t => t.Requests)
                .HasForeignKey(e => e.PPETypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ApprovedBy)
                .WithMany()
                .HasForeignKey(e => e.ApprovedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.FulfilledByAssignment)
                .WithMany()
                .HasForeignKey(e => e.FulfilledByAssignmentId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // UserSize configuration
        modelBuilder.Entity<UserSize>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.PPETypeId);
            entity.HasIndex(e => new { e.UserId, e.PPETypeId }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserSizes)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PPEType)
                .WithMany(t => t.UserSizes)
                .HasForeignKey(e => e.PPETypeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PPEInventory configuration
        modelBuilder.Entity<PPEInventory>(entity =>
        {
            entity.ToTable("PPEInventory");
            entity.HasIndex(e => e.PPETypeId);
            entity.HasIndex(e => new { e.PPETypeId, e.Size }).IsUnique();

            entity.HasOne(e => e.PPEType)
                .WithMany(t => t.Inventory)
                .HasForeignKey(e => e.PPETypeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // PPENotification configuration
        modelBuilder.Entity<PPENotification>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.IsRead);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => new { e.UserId, e.IsRead });

            entity.HasOne(e => e.User)
                .WithMany(u => u.PPENotifications)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.PPEItem)
                .WithMany()
                .HasForeignKey(e => e.PPEItemId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.PPEAssignment)
                .WithMany()
                .HasForeignKey(e => e.PPEAssignmentId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.PPERequest)
                .WithMany()
                .HasForeignKey(e => e.PPERequestId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // CertificationType configuration
        modelBuilder.Entity<CertificationType>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.IsMandatory);
        });

        // EmployeeCertification configuration
        modelBuilder.Entity<EmployeeCertification>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.CertificationTypeId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ExpiryDate);
            entity.HasIndex(e => new { e.UserId, e.CertificationTypeId, e.Status });

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.CertificationType)
                .WithMany(t => t.EmployeeCertifications)
                .HasForeignKey(e => e.CertificationTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.CreatedBy)
                .WithMany()
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.RenewedFrom)
                .WithMany(c => c.Renewals)
                .HasForeignKey(e => e.RenewedFromId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Leave Management configuration

        // LeaveType configuration
        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.IsActive);
        });

        // LeaveBalance configuration
        modelBuilder.Entity<LeaveBalance>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Year);
            entity.HasIndex(e => new { e.UserId, e.Year }).IsUnique();

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Computed properties
            entity.Ignore(e => e.VacationDaysRemaining);
            entity.Ignore(e => e.ROLHoursRemaining);
            entity.Ignore(e => e.PermitHoursRemaining);
            entity.Ignore(e => e.OvertimeHoursRemaining);
        });

        // LeaveRequest configuration
        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.LeaveTypeId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.StartDate);
            entity.HasIndex(e => e.EndDate);
            entity.HasIndex(e => new { e.UserId, e.Status });
            entity.HasIndex(e => new { e.StartDate, e.EndDate });

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.LeaveType)
                .WithMany(t => t.LeaveRequests)
                .HasForeignKey(e => e.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ApprovedByUser)
                .WithMany()
                .HasForeignKey(e => e.ApprovedByUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // PublicHoliday configuration
        modelBuilder.Entity<PublicHoliday>(entity =>
        {
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => e.Year);
            entity.HasIndex(e => new { e.Year, e.Date }).IsUnique();
        });

        // Project Management configuration

        // Project configuration
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.StartDate);
            entity.HasIndex(e => e.EndDate);
            entity.HasIndex(e => e.ProjectManagerId);

            entity.HasOne(e => e.ProjectManager)
                .WithMany()
                .HasForeignKey(e => e.ProjectManagerId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ProjectAssignment configuration
        modelBuilder.Entity<ProjectAssignment>(entity =>
        {
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => new { e.ProjectId, e.UserId });

            entity.HasOne(e => e.Project)
                .WithMany(p => p.Assignments)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ProjectTimeEntry configuration
        modelBuilder.Entity<ProjectTimeEntry>(entity =>
        {
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => new { e.ProjectId, e.Date });
            entity.HasIndex(e => new { e.UserId, e.Date });

            entity.HasOne(e => e.Project)
                .WithMany(p => p.TimeEntries)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Task)
                .WithMany(t => t.TimeEntries)
                .HasForeignKey(e => e.TaskId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ApprovedByUser)
                .WithMany()
                .HasForeignKey(e => e.ApprovedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.TimeEntry)
                .WithMany()
                .HasForeignKey(e => e.TimeEntryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ProjectTask configuration
        modelBuilder.Entity<ProjectTask>(entity =>
        {
            entity.HasIndex(e => e.ProjectId);
            entity.HasIndex(e => e.AssignedToUserId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.Priority);
            entity.HasIndex(e => e.DueDate);

            entity.HasOne(e => e.Project)
                .WithMany(p => p.Tasks)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.AssignedToUser)
                .WithMany()
                .HasForeignKey(e => e.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.ParentTask)
                .WithMany(t => t.SubTasks)
                .HasForeignKey(e => e.ParentTaskId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Document Management configuration

        // DocumentCategory configuration
        modelBuilder.Entity<DocumentCategory>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.DisplayOrder);
        });

        // EmployeeDocument configuration
        modelBuilder.Entity<EmployeeDocument>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.DocumentCategoryId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.ExpiryDate);
            entity.HasIndex(e => new { e.UserId, e.DocumentCategoryId });

            // NEW: Indexes for document linking
            entity.HasIndex(e => e.CertificationId);
            entity.HasIndex(e => e.PPEAssignmentId);
            entity.HasIndex(e => e.AssignedToUserId);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Category)
                .WithMany(c => c.Documents)
                .HasForeignKey(e => e.DocumentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.UploadedBy)
                .WithMany()
                .HasForeignKey(e => e.UploadedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.PreviousVersion)
                .WithMany()
                .HasForeignKey(e => e.PreviousVersionId)
                .OnDelete(DeleteBehavior.SetNull);

            // NEW: Document linking relationships
            entity.HasOne(e => e.Certification)
                .WithMany(c => c.Documents)
                .HasForeignKey(e => e.CertificationId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.PPEAssignment)
                .WithMany(p => p.Documents)
                .HasForeignKey(e => e.PPEAssignmentId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.AssignedToUser)
                .WithMany()
                .HasForeignKey(e => e.AssignedToUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Ignore computed properties
            entity.Ignore(e => e.IsExpired);
            entity.Ignore(e => e.IsExpiringSoon);
        });

        // Training and Skills configuration

        // Course configuration
        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasIndex(e => e.Code).IsUnique();
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.IsMandatory);
        });

        // Training configuration
        modelBuilder.Entity<Training>(entity =>
        {
            entity.HasIndex(e => e.CourseId);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.StartDate);
            entity.HasIndex(e => e.EndDate);
            entity.HasIndex(e => new { e.StartDate, e.EndDate });

            entity.HasOne(e => e.Course)
                .WithMany(c => c.Trainings)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // TrainingParticipant configuration
        modelBuilder.Entity<TrainingParticipant>(entity =>
        {
            entity.HasIndex(e => e.TrainingId);
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.EnrollmentStatus);
            entity.HasIndex(e => e.IsCompleted);
            entity.HasIndex(e => new { e.TrainingId, e.UserId }).IsUnique();

            entity.HasOne(e => e.Training)
                .WithMany(t => t.Participants)
                .HasForeignKey(e => e.TrainingId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Skill configuration
        modelBuilder.Entity<Skill>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.IsActive);
        });

        // EmployeeSkill configuration
        modelBuilder.Entity<EmployeeSkill>(entity =>
        {
            entity.HasIndex(e => e.UserId);
            entity.HasIndex(e => e.SkillId);
            entity.HasIndex(e => e.ProficiencyLevel);
            entity.HasIndex(e => e.IsVerified);
            entity.HasIndex(e => new { e.UserId, e.SkillId });

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Skill)
                .WithMany(s => s.EmployeeSkills)
                .HasForeignKey(e => e.SkillId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.TrainingParticipant)
                .WithMany()
                .HasForeignKey(e => e.TrainingParticipantId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // CourseSkill configuration
        modelBuilder.Entity<CourseSkill>(entity =>
        {
            entity.HasIndex(e => e.CourseId);
            entity.HasIndex(e => e.SkillId);
            entity.HasIndex(e => new { e.CourseId, e.SkillId }).IsUnique();

            entity.HasOne(e => e.Course)
                .WithMany(c => c.CourseSkills)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Skill)
                .WithMany(s => s.CourseSkills)
                .HasForeignKey(e => e.SkillId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
