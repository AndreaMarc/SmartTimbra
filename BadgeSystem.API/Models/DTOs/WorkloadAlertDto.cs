namespace BadgeSystem.API.Models.DTOs;

public class WorkloadAlertDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public string AlertType { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
    public decimal? MetricValue { get; set; }
    public decimal? ThresholdValue { get; set; }
    public bool IsAcknowledged { get; set; }
    public int? AcknowledgedById { get; set; }
    public string? AcknowledgedByName { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class WorkloadDashboardDto
{
    public int TotalAlerts { get; set; }
    public int CriticalAlerts { get; set; }
    public int WarningAlerts { get; set; }
    public int UnacknowledgedAlerts { get; set; }
    public int EmployeesInOverload { get; set; }
    public List<WorkloadAlertDto> RecentAlerts { get; set; } = new List<WorkloadAlertDto>();
    public List<DepartmentWorkloadDto> DepartmentWorkloads { get; set; } = new List<DepartmentWorkloadDto>();
}

public class DepartmentWorkloadDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public int AlertCount { get; set; }
    public int CriticalAlertCount { get; set; }
    public decimal AverageOvertimeHours { get; set; }
}

public class AnalyzeWorkloadRequest
{
    public List<int>? UserIds { get; set; }
    public int? DepartmentId { get; set; }
    public DateTime PeriodStart { get; set; }
    public DateTime PeriodEnd { get; set; }
}

public class AcknowledgeAlertRequest
{
    public List<int> AlertIds { get; set; } = new List<int>();
}
