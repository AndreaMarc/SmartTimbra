namespace BadgeSystem.API.Models.DTOs;

public class MonthlyWorkloadAnalysisDto
{
    public List<EmployeeWorkloadDto> EmployeeWorkloads { get; set; } = new();
}

public class EmployeeWorkloadDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public decimal ExpectedHours { get; set; }
    public decimal ActualHours { get; set; }
    public decimal OvertimeHours { get; set; }
    public decimal TotalHours { get; set; }
    public decimal WorkloadPercentage { get; set; }
    public string WorkloadStatus { get; set; } = string.Empty;
}
