using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BadgeSystem.API.Models.Entities;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string BadgeCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = "Employee"; // Admin, Manager, Employee

    public int? DepartmentId { get; set; }

    [ForeignKey(nameof(DepartmentId))]
    public Department? Department { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // HR Module fields
    public int? CurrentWorkScheduleId { get; set; }
    public int? DefaultSiteId { get; set; }

    // PPE Module fields
    /// <summary>
    /// Indica se l'utente ha completato il form taglie al primo accesso
    /// </summary>
    public bool HasCompletedSizeForm { get; set; } = false;

    public DateTime? SizeFormCompletedAt { get; set; }

    // Navigation properties
    public virtual ICollection<PhysicalBadge> PhysicalBadges { get; set; } = new List<PhysicalBadge>();
    public virtual ICollection<TimeEntry> TimeEntries { get; set; } = new List<TimeEntry>();
    public virtual ICollection<WorkSession> WorkSessions { get; set; } = new List<WorkSession>();

    // HR Module navigation properties
    [ForeignKey(nameof(CurrentWorkScheduleId))]
    public WorkSchedule? CurrentWorkSchedule { get; set; }

    [ForeignKey(nameof(DefaultSiteId))]
    public Site? DefaultSite { get; set; }

    public virtual ICollection<WorkSchedule> WorkSchedules { get; set; } = new List<WorkSchedule>();
    public virtual ICollection<UserGroup> UserGroups { get; set; } = new List<UserGroup>();
    public virtual ICollection<UserSite> UserSites { get; set; } = new List<UserSite>();
    public virtual ICollection<VehicleAssignment> VehicleAssignments { get; set; } = new List<VehicleAssignment>();
    public virtual ICollection<OvertimeRecord> OvertimeRecords { get; set; } = new List<OvertimeRecord>();
    public virtual ICollection<WorkloadAlert> WorkloadAlerts { get; set; } = new List<WorkloadAlert>();

    // PPE Module navigation properties
    public virtual ICollection<UserSize> UserSizes { get; set; } = new List<UserSize>();
    public virtual ICollection<PPERequest> PPERequests { get; set; } = new List<PPERequest>();
    public virtual ICollection<PPENotification> PPENotifications { get; set; } = new List<PPENotification>();

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";
}
