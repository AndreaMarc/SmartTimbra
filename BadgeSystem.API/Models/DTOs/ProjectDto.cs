namespace BadgeSystem.API.Models.DTOs;

// ============ Project DTOs ============

public class ProjectDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ClientName { get; set; }
    public string? ClientContact { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal? BudgetHours { get; set; }
    public decimal? BudgetAmount { get; set; }
    public decimal ActualHours { get; set; }
    public decimal ActualCost { get; set; }
    public int? ProjectManagerId { get; set; }
    public string? ProjectManagerName { get; set; }
    public bool IsBillable { get; set; }
    public decimal? HourlyRate { get; set; }
    public string? Notes { get; set; }
    public int TeamSize { get; set; }
    public decimal BudgetProgress { get; set; } // % budget utilizzato
}

public class CreateProjectDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ClientName { get; set; }
    public string? ClientContact { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = "Active";
    public decimal? BudgetHours { get; set; }
    public decimal? BudgetAmount { get; set; }
    public int? ProjectManagerId { get; set; }
    public bool IsBillable { get; set; } = true;
    public decimal? HourlyRate { get; set; }
    public string? Notes { get; set; }
}

public class UpdateProjectDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ClientName { get; set; }
    public string? ClientContact { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal? BudgetHours { get; set; }
    public decimal? BudgetAmount { get; set; }
    public int? ProjectManagerId { get; set; }
    public bool IsBillable { get; set; }
    public decimal? HourlyRate { get; set; }
    public string? Notes { get; set; }
}

// ============ Project Assignment DTOs ============

public class ProjectAssignmentDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string ProjectCode { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Role { get; set; }
    public decimal? HourlyRate { get; set; }
    public int AllocationPercentage { get; set; }
    public bool IsActive { get; set; }
    public decimal TotalHoursLogged { get; set; }
}

public class CreateProjectAssignmentDto
{
    public int ProjectId { get; set; }
    public int UserId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Role { get; set; }
    public decimal? HourlyRate { get; set; }
    public int AllocationPercentage { get; set; } = 100;
}

// ============ Project Time Entry DTOs ============

public class ProjectTimeEntryDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string ProjectCode { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string? Description { get; set; }
    public bool IsBillable { get; set; }
    public decimal? BillingRate { get; set; }
    public decimal? Cost { get; set; }
    public int? TaskId { get; set; }
    public string? TaskTitle { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? ApprovedByUserId { get; set; }
    public string? ApprovedByName { get; set; }
    public DateTime? ApprovedDate { get; set; }
}

public class CreateProjectTimeEntryDto
{
    public int ProjectId { get; set; }
    public int UserId { get; set; }
    public DateTime Date { get; set; }
    public decimal Hours { get; set; }
    public string? Description { get; set; }
    public bool IsBillable { get; set; } = true;
    public int? TaskId { get; set; }
}

// ============ Project Task DTOs ============

public class ProjectTaskDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? AssignedToUserId { get; set; }
    public string? AssignedToName { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public decimal? EstimatedHours { get; set; }
    public decimal ActualHours { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public int? ParentTaskId { get; set; }
    public int SubTaskCount { get; set; }
}

public class CreateProjectTaskDto
{
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? AssignedToUserId { get; set; }
    public string Status { get; set; } = "Todo";
    public string Priority { get; set; } = "Medium";
    public decimal? EstimatedHours { get; set; }
    public DateTime? DueDate { get; set; }
    public int? ParentTaskId { get; set; }
}

// ============ Dashboard & Reports ============

public class ProjectDashboardDto
{
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int CompletedProjects { get; set; }
    public decimal TotalHoursLogged { get; set; }
    public decimal TotalRevenue { get; set; }
    public List<ProjectDto> ActiveProjectsList { get; set; } = new();
    public List<ProjectDto> OverBudgetProjects { get; set; } = new();
    public List<ProjectTimeEntryDto> PendingTimeEntries { get; set; } = new();
}

public class ProjectStatsDto
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
    public string ProjectCode { get; set; } = string.Empty;
    public decimal BudgetHours { get; set; }
    public decimal ActualHours { get; set; }
    public decimal HoursRemaining { get; set; }
    public decimal BudgetAmount { get; set; }
    public decimal ActualCost { get; set; }
    public decimal CostRemaining { get; set; }
    public int TeamSize { get; set; }
    public int TasksTotal { get; set; }
    public int TasksCompleted { get; set; }
    public decimal Progress { get; set; }
}
