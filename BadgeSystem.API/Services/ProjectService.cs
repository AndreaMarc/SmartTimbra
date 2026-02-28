using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class ProjectService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProjectService> _logger;

    public ProjectService(ApplicationDbContext context, ILogger<ProjectService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ============ Projects ============

    public async Task<List<ProjectDto>> GetAllProjectsAsync(string? status = null)
    {
        var query = _context.Projects
            .Include(p => p.ProjectManager)
            .Include(p => p.Assignments)
            .Include(p => p.TimeEntries)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status))
            query = query.Where(p => p.Status == status);

        var projects = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();

        return projects.Select(MapToProjectDto).ToList();
    }

    public async Task<ProjectDto?> GetProjectByIdAsync(int id)
    {
        var project = await _context.Projects
            .Include(p => p.ProjectManager)
            .Include(p => p.Assignments)
            .Include(p => p.TimeEntries)
            .FirstOrDefaultAsync(p => p.Id == id);

        return project == null ? null : MapToProjectDto(project);
    }

    public async Task<ProjectDto> CreateProjectAsync(CreateProjectDto dto)
    {
        var project = new Project
        {
            Code = dto.Code,
            Name = dto.Name,
            Description = dto.Description,
            ClientName = dto.ClientName,
            ClientContact = dto.ClientContact,
            StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate?.Date,
            Status = dto.Status,
            BudgetHours = dto.BudgetHours,
            BudgetAmount = dto.BudgetAmount,
            ProjectManagerId = dto.ProjectManagerId,
            IsBillable = dto.IsBillable,
            HourlyRate = dto.HourlyRate,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Projects.Add(project);
        await _context.SaveChangesAsync();

        return (await GetProjectByIdAsync(project.Id))!;
    }

    public async Task<ProjectDto?> UpdateProjectAsync(int id, UpdateProjectDto dto)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return null;

        project.Name = dto.Name;
        project.Description = dto.Description;
        project.ClientName = dto.ClientName;
        project.ClientContact = dto.ClientContact;
        project.StartDate = dto.StartDate.Date;
        project.EndDate = dto.EndDate?.Date;
        project.Status = dto.Status;
        project.BudgetHours = dto.BudgetHours;
        project.BudgetAmount = dto.BudgetAmount;
        project.ProjectManagerId = dto.ProjectManagerId;
        project.IsBillable = dto.IsBillable;
        project.HourlyRate = dto.HourlyRate;
        project.Notes = dto.Notes;
        project.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetProjectByIdAsync(id);
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project == null) return false;

        _context.Projects.Remove(project);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<ProjectStatsDto?> GetProjectStatsAsync(int id)
    {
        var project = await _context.Projects
            .Include(p => p.Assignments)
            .Include(p => p.TimeEntries)
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project == null) return null;

        var tasksCompleted = project.Tasks.Count(t => t.Status == "Done");

        return new ProjectStatsDto
        {
            ProjectId = project.Id,
            ProjectName = project.Name,
            ProjectCode = project.Code,
            BudgetHours = project.BudgetHours ?? 0,
            ActualHours = project.ActualHours,
            HoursRemaining = (project.BudgetHours ?? 0) - project.ActualHours,
            BudgetAmount = project.BudgetAmount ?? 0,
            ActualCost = project.ActualCost,
            CostRemaining = (project.BudgetAmount ?? 0) - project.ActualCost,
            TeamSize = project.Assignments.Count(a => a.IsActive),
            TasksTotal = project.Tasks.Count,
            TasksCompleted = tasksCompleted,
            Progress = project.Tasks.Count > 0 ? (decimal)tasksCompleted / project.Tasks.Count * 100 : 0
        };
    }

    // ============ Assignments ============

    public async Task<List<ProjectAssignmentDto>> GetAssignmentsAsync(int? projectId = null, int? userId = null)
    {
        var query = _context.ProjectAssignments
            .Include(a => a.Project)
            .Include(a => a.User)
            .AsQueryable();

        if (projectId.HasValue)
            query = query.Where(a => a.ProjectId == projectId.Value);

        if (userId.HasValue)
            query = query.Where(a => a.UserId == userId.Value);

        var assignments = await query.ToListAsync();

        return assignments.Select(a => new ProjectAssignmentDto
        {
            Id = a.Id,
            ProjectId = a.ProjectId,
            ProjectName = a.Project.Name,
            ProjectCode = a.Project.Code,
            UserId = a.UserId,
            UserFullName = $"{a.User.FirstName} {a.User.LastName}",
            StartDate = a.StartDate,
            EndDate = a.EndDate,
            Role = a.Role,
            HourlyRate = a.HourlyRate,
            AllocationPercentage = a.AllocationPercentage,
            IsActive = a.IsActive,
            TotalHoursLogged = _context.ProjectTimeEntries
                .Where(te => te.ProjectId == a.ProjectId && te.UserId == a.UserId)
                .Sum(te => te.Hours)
        }).ToList();
    }

    public async Task<ProjectAssignmentDto> CreateAssignmentAsync(CreateProjectAssignmentDto dto)
    {
        var assignment = new ProjectAssignment
        {
            ProjectId = dto.ProjectId,
            UserId = dto.UserId,
            StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate?.Date,
            Role = dto.Role,
            HourlyRate = dto.HourlyRate,
            AllocationPercentage = dto.AllocationPercentage,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.ProjectAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        return (await GetAssignmentsAsync(dto.ProjectId, dto.UserId)).First();
    }

    public async Task<bool> DeleteAssignmentAsync(int id)
    {
        var assignment = await _context.ProjectAssignments.FindAsync(id);
        if (assignment == null) return false;

        _context.ProjectAssignments.Remove(assignment);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============ Time Entries ============

    public async Task<List<ProjectTimeEntryDto>> GetTimeEntriesAsync(
        int? projectId = null,
        int? userId = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        string? status = null)
    {
        var query = _context.ProjectTimeEntries
            .Include(te => te.Project)
            .Include(te => te.User)
            .Include(te => te.Task)
            .Include(te => te.ApprovedByUser)
            .AsQueryable();

        if (projectId.HasValue)
            query = query.Where(te => te.ProjectId == projectId.Value);

        if (userId.HasValue)
            query = query.Where(te => te.UserId == userId.Value);

        if (startDate.HasValue)
            query = query.Where(te => te.Date >= startDate.Value.Date);

        if (endDate.HasValue)
            query = query.Where(te => te.Date <= endDate.Value.Date);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(te => te.Status == status);

        var entries = await query.OrderByDescending(te => te.Date).ToListAsync();

        return entries.Select(te => new ProjectTimeEntryDto
        {
            Id = te.Id,
            ProjectId = te.ProjectId,
            ProjectName = te.Project.Name,
            ProjectCode = te.Project.Code,
            UserId = te.UserId,
            UserFullName = $"{te.User.FirstName} {te.User.LastName}",
            Date = te.Date,
            Hours = te.Hours,
            Description = te.Description,
            IsBillable = te.IsBillable,
            BillingRate = te.BillingRate,
            Cost = te.Cost,
            TaskId = te.TaskId,
            TaskTitle = te.Task?.Title,
            Status = te.Status,
            ApprovedByUserId = te.ApprovedByUserId,
            ApprovedByName = te.ApprovedByUser != null
                ? $"{te.ApprovedByUser.FirstName} {te.ApprovedByUser.LastName}"
                : null,
            ApprovedDate = te.ApprovedDate
        }).ToList();
    }

    public async Task<ProjectTimeEntryDto> CreateTimeEntryAsync(CreateProjectTimeEntryDto dto)
    {
        // Get hourly rate (from assignment or project default)
        var assignment = await _context.ProjectAssignments
            .FirstOrDefaultAsync(a => a.ProjectId == dto.ProjectId && a.UserId == dto.UserId && a.IsActive);

        var project = await _context.Projects.FindAsync(dto.ProjectId);

        var billingRate = assignment?.HourlyRate ?? project?.HourlyRate ?? 0;
        var cost = dto.Hours * billingRate;

        var entry = new ProjectTimeEntry
        {
            ProjectId = dto.ProjectId,
            UserId = dto.UserId,
            Date = dto.Date.Date,
            Hours = dto.Hours,
            Description = dto.Description,
            IsBillable = dto.IsBillable,
            BillingRate = billingRate,
            Cost = cost,
            TaskId = dto.TaskId,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.ProjectTimeEntries.Add(entry);

        // Update project totals
        if (project != null)
        {
            project.ActualHours += dto.Hours;
            project.ActualCost += cost;
            project.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return (await GetTimeEntriesAsync(dto.ProjectId, dto.UserId)).First(te => te.Id == entry.Id);
    }

    public async Task<ProjectTimeEntryDto?> ApproveTimeEntryAsync(int id, int approvedByUserId)
    {
        var entry = await _context.ProjectTimeEntries.FindAsync(id);
        if (entry == null || entry.Status != "Pending") return null;

        entry.Status = "Approved";
        entry.ApprovedByUserId = approvedByUserId;
        entry.ApprovedDate = DateTime.UtcNow;
        entry.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetTimeEntriesAsync()).First(te => te.Id == id);
    }

    public async Task<ProjectTimeEntryDto?> RejectTimeEntryAsync(int id, int rejectedByUserId)
    {
        var entry = await _context.ProjectTimeEntries.FindAsync(id);
        if (entry == null || entry.Status != "Pending") return null;

        entry.Status = "Rejected";
        entry.ApprovedByUserId = rejectedByUserId;
        entry.ApprovedDate = DateTime.UtcNow;
        entry.UpdatedAt = DateTime.UtcNow;

        // Remove from project totals
        var project = await _context.Projects.FindAsync(entry.ProjectId);
        if (project != null)
        {
            project.ActualHours -= entry.Hours;
            project.ActualCost -= entry.Cost ?? 0;
            project.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return (await GetTimeEntriesAsync()).First(te => te.Id == id);
    }

    public async Task<bool> DeleteTimeEntryAsync(int id)
    {
        var entry = await _context.ProjectTimeEntries.FindAsync(id);
        if (entry == null) return false;

        _context.ProjectTimeEntries.Remove(entry);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============ Tasks ============

    public async Task<List<ProjectTaskDto>> GetTasksAsync(int projectId, string? status = null)
    {
        var query = _context.ProjectTasks
            .Include(t => t.AssignedToUser)
            .Include(t => t.SubTasks)
            .Where(t => t.ProjectId == projectId);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(t => t.Status == status);

        var tasks = await query.OrderBy(t => t.DueDate).ToListAsync();

        return tasks.Select(t => new ProjectTaskDto
        {
            Id = t.Id,
            ProjectId = t.ProjectId,
            Title = t.Title,
            Description = t.Description,
            AssignedToUserId = t.AssignedToUserId,
            AssignedToName = t.AssignedToUser != null
                ? $"{t.AssignedToUser.FirstName} {t.AssignedToUser.LastName}"
                : null,
            Status = t.Status,
            Priority = t.Priority,
            EstimatedHours = t.EstimatedHours,
            ActualHours = t.ActualHours,
            DueDate = t.DueDate,
            CompletedDate = t.CompletedDate,
            ParentTaskId = t.ParentTaskId,
            SubTaskCount = t.SubTasks.Count
        }).ToList();
    }

    public async Task<ProjectTaskDto> CreateTaskAsync(CreateProjectTaskDto dto)
    {
        var task = new ProjectTask
        {
            ProjectId = dto.ProjectId,
            Title = dto.Title,
            Description = dto.Description,
            AssignedToUserId = dto.AssignedToUserId,
            Status = dto.Status,
            Priority = dto.Priority,
            EstimatedHours = dto.EstimatedHours,
            DueDate = dto.DueDate?.Date,
            ParentTaskId = dto.ParentTaskId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.ProjectTasks.Add(task);
        await _context.SaveChangesAsync();

        return (await GetTasksAsync(dto.ProjectId)).First(t => t.Id == task.Id);
    }

    public async Task<ProjectTaskDto?> UpdateTaskAsync(int id, CreateProjectTaskDto dto)
    {
        var task = await _context.ProjectTasks.FindAsync(id);
        if (task == null) return null;

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.AssignedToUserId = dto.AssignedToUserId;
        task.Status = dto.Status;
        task.Priority = dto.Priority;
        task.EstimatedHours = dto.EstimatedHours;
        task.DueDate = dto.DueDate?.Date;
        task.UpdatedAt = DateTime.UtcNow;

        if (dto.Status == "Done" && task.CompletedDate == null)
            task.CompletedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetTasksAsync(task.ProjectId)).First(t => t.Id == id);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _context.ProjectTasks.FindAsync(id);
        if (task == null) return false;

        _context.ProjectTasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============ Dashboard ============

    public async Task<ProjectDashboardDto> GetDashboardAsync()
    {
        var allProjects = await _context.Projects
            .Include(p => p.ProjectManager)
            .Include(p => p.Assignments)
            .Include(p => p.TimeEntries)
            .ToListAsync();

        var activeProjects = allProjects.Where(p => p.Status == "Active").ToList();
        var completedProjects = allProjects.Where(p => p.Status == "Completed").ToList();

        var overBudgetProjects = activeProjects
            .Where(p => p.BudgetHours.HasValue && p.ActualHours > p.BudgetHours.Value)
            .Take(10)
            .ToList();

        var pendingTimeEntries = await _context.ProjectTimeEntries
            .Include(te => te.Project)
            .Include(te => te.User)
            .Where(te => te.Status == "Pending")
            .OrderBy(te => te.Date)
            .Take(20)
            .ToListAsync();

        return new ProjectDashboardDto
        {
            TotalProjects = allProjects.Count,
            ActiveProjects = activeProjects.Count,
            CompletedProjects = completedProjects.Count,
            TotalHoursLogged = allProjects.Sum(p => p.ActualHours),
            TotalRevenue = allProjects.Where(p => p.IsBillable).Sum(p => p.ActualCost),
            ActiveProjectsList = activeProjects.Select(MapToProjectDto).ToList(),
            OverBudgetProjects = overBudgetProjects.Select(MapToProjectDto).ToList(),
            PendingTimeEntries = pendingTimeEntries.Select(te => new ProjectTimeEntryDto
            {
                Id = te.Id,
                ProjectId = te.ProjectId,
                ProjectName = te.Project.Name,
                ProjectCode = te.Project.Code,
                UserId = te.UserId,
                UserFullName = $"{te.User.FirstName} {te.User.LastName}",
                Date = te.Date,
                Hours = te.Hours,
                Description = te.Description,
                Status = te.Status
            }).ToList()
        };
    }

    // ============ Helper Methods ============

    private ProjectDto MapToProjectDto(Project project)
    {
        var budgetProgress = project.BudgetHours.HasValue && project.BudgetHours.Value > 0
            ? (project.ActualHours / project.BudgetHours.Value) * 100
            : 0;

        return new ProjectDto
        {
            Id = project.Id,
            Code = project.Code,
            Name = project.Name,
            Description = project.Description,
            ClientName = project.ClientName,
            ClientContact = project.ClientContact,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Status = project.Status,
            BudgetHours = project.BudgetHours,
            BudgetAmount = project.BudgetAmount,
            ActualHours = project.ActualHours,
            ActualCost = project.ActualCost,
            ProjectManagerId = project.ProjectManagerId,
            ProjectManagerName = project.ProjectManager != null
                ? $"{project.ProjectManager.FirstName} {project.ProjectManager.LastName}"
                : null,
            IsBillable = project.IsBillable,
            HourlyRate = project.HourlyRate,
            Notes = project.Notes,
            TeamSize = project.Assignments.Count(a => a.IsActive),
            BudgetProgress = budgetProgress
        };
    }
}
