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
    }
}
