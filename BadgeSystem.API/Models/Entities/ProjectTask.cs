namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Project Task - Task/milestone progetto
/// </summary>
public class ProjectTask
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int? AssignedToUserId { get; set; }

    public string Status { get; set; } = "Todo"; // Todo, InProgress, Testing, Done, Blocked

    public string Priority { get; set; } = "Medium"; // Low, Medium, High, Critical

    public decimal? EstimatedHours { get; set; }

    public decimal ActualHours { get; set; } = 0;

    public DateTime? DueDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    public int? ParentTaskId { get; set; } // Per subtask

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public virtual Project Project { get; set; } = null!;
    public virtual User? AssignedToUser { get; set; }
    public virtual ProjectTask? ParentTask { get; set; }
    public virtual ICollection<ProjectTask> SubTasks { get; set; } = new List<ProjectTask>();
    public virtual ICollection<ProjectTimeEntry> TimeEntries { get; set; } = new List<ProjectTimeEntry>();
}
