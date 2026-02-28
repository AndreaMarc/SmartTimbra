namespace BadgeSystem.API.Models.DTOs;

/// <summary>
/// DTOs for Advanced Reporting and Business Intelligence Module
/// </summary>

// ============ Dashboard KPIs ============

public class ExecutiveDashboardDto
{
    public DateTime GeneratedAt { get; set; }
    public AttendanceKPIsDto AttendanceKPIs { get; set; } = new();
    public LeaveKPIsDto LeaveKPIs { get; set; } = new();
    public ProjectKPIsDto ProjectKPIs { get; set; } = new();
    public CostKPIsDto CostKPIs { get; set; } = new();
    public List<DepartmentSummaryDto> DepartmentSummaries { get; set; } = new();
    public List<TrendDataDto> AttendanceTrend { get; set; } = new();
}

public class AttendanceKPIsDto
{
    public int TotalEmployees { get; set; }
    public int PresentToday { get; set; }
    public int AbsentToday { get; set; }
    public int OnLeaveToday { get; set; }
    public decimal AttendanceRate { get; set; }
    public decimal AverageHoursPerDay { get; set; }
    public decimal OvertimeHoursThisMonth { get; set; }
}

public class LeaveKPIsDto
{
    public int PendingRequests { get; set; }
    public int ApprovedThisMonth { get; set; }
    public decimal AverageLeaveBalance { get; set; }
    public int EmployeesWithLowBalance { get; set; }
    public List<LeaveTypeUsageDto> LeaveTypeUsage { get; set; } = new();
}

public class ProjectKPIsDto
{
    public int ActiveProjects { get; set; }
    public int CompletedThisMonth { get; set; }
    public int OverBudgetProjects { get; set; }
    public decimal TotalBudget { get; set; }
    public decimal TotalActualCost { get; set; }
    public decimal BudgetUtilization { get; set; }
    public decimal TotalHoursLogged { get; set; }
}

public class CostKPIsDto
{
    public decimal TotalPayrollCost { get; set; }
    public decimal OvertimeCost { get; set; }
    public decimal ProjectCost { get; set; }
    public decimal TotalCostThisMonth { get; set; }
    public decimal CostPerEmployee { get; set; }
}

public class DepartmentSummaryDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public int PresentToday { get; set; }
    public decimal AttendanceRate { get; set; }
    public decimal AverageOvertimeHours { get; set; }
    public int ActiveProjects { get; set; }
    public decimal TotalCost { get; set; }
}

public class TrendDataDto
{
    public DateTime Date { get; set; }
    public decimal Value { get; set; }
    public string Label { get; set; } = string.Empty;
}

public class LeaveTypeUsageDto
{
    public string LeaveTypeName { get; set; } = string.Empty;
    public int RequestCount { get; set; }
    public decimal TotalDays { get; set; }
    public string Color { get; set; } = string.Empty;
}

// ============ Report Definitions ============

public class ReportDefinitionDto
{
    public string ReportType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> AvailableFilters { get; set; } = new();
    public List<string> AvailableExportFormats { get; set; } = new();
}

public class ReportRequestDto
{
    public string ReportType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? DepartmentId { get; set; }
    public int? UserId { get; set; }
    public int? ProjectId { get; set; }
    public List<string>? AdditionalFilters { get; set; }
}

public class ReportResultDto
{
    public string ReportType { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public ReportRequestDto Filters { get; set; } = new();
    public object Data { get; set; } = new();
    public ReportSummaryDto Summary { get; set; } = new();
}

public class ReportSummaryDto
{
    public int TotalRecords { get; set; }
    public Dictionary<string, object> Aggregates { get; set; } = new();
}

// ============ Attendance Reports ============

public class AttendanceReportDto
{
    public List<AttendanceReportRowDto> Rows { get; set; } = new();
    public AttendanceReportSummaryDto Summary { get; set; } = new();
}

public class AttendanceReportRowDto
{
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int TotalDays { get; set; }
    public int PresentDays { get; set; }
    public int AbsentDays { get; set; }
    public int LeaveDays { get; set; }
    public decimal AttendanceRate { get; set; }
    public decimal TotalHours { get; set; }
    public decimal OvertimeHours { get; set; }
}

public class AttendanceReportSummaryDto
{
    public int TotalEmployees { get; set; }
    public decimal AverageAttendanceRate { get; set; }
    public decimal TotalHours { get; set; }
    public decimal TotalOvertimeHours { get; set; }
    public int TotalAbsences { get; set; }
}

// ============ Leave Reports ============

public class LeaveReportDto
{
    public List<LeaveReportRowDto> Rows { get; set; } = new();
    public LeaveReportSummaryDto Summary { get; set; } = new();
}

public class LeaveReportRowDto
{
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string LeaveType { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Days { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class LeaveReportSummaryDto
{
    public int TotalRequests { get; set; }
    public decimal TotalDays { get; set; }
    public Dictionary<string, int> ByStatus { get; set; } = new();
    public Dictionary<string, decimal> ByLeaveType { get; set; } = new();
}

// ============ Project Reports ============

public class ProjectReportDto
{
    public List<ProjectReportRowDto> Rows { get; set; } = new();
    public ProjectReportSummaryDto Summary { get; set; } = new();
}

public class ProjectReportRowDto
{
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public decimal? BudgetHours { get; set; }
    public decimal ActualHours { get; set; }
    public decimal HoursVariance { get; set; }
    public decimal? BudgetAmount { get; set; }
    public decimal ActualCost { get; set; }
    public decimal CostVariance { get; set; }
    public decimal ProgressPercentage { get; set; }
}

public class ProjectReportSummaryDto
{
    public int TotalProjects { get; set; }
    public decimal TotalBudgetHours { get; set; }
    public decimal TotalActualHours { get; set; }
    public decimal TotalBudgetAmount { get; set; }
    public decimal TotalActualCost { get; set; }
    public int OnBudgetCount { get; set; }
    public int OverBudgetCount { get; set; }
}

// ============ Cost Reports ============

public class CostReportDto
{
    public List<CostReportRowDto> Rows { get; set; } = new();
    public CostReportSummaryDto Summary { get; set; } = new();
}

public class CostReportRowDto
{
    public string Category { get; set; } = string.Empty;
    public string SubCategory { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public decimal Amount { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class CostReportSummaryDto
{
    public decimal TotalCost { get; set; }
    public Dictionary<string, decimal> ByCategory { get; set; } = new();
    public Dictionary<string, decimal> ByDepartment { get; set; } = new();
}

// ============ Workload Reports ============

public class WorkloadReportDto
{
    public List<WorkloadReportRowDto> Rows { get; set; } = new();
    public WorkloadReportSummaryDto Summary { get; set; } = new();
}

public class WorkloadReportRowDto
{
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public int ActiveProjects { get; set; }
    public decimal TotalAllocatedHours { get; set; }
    public decimal ActualHoursWorked { get; set; }
    public int AllocationPercentage { get; set; }
    public string WorkloadStatus { get; set; } = string.Empty; // Underutilized, Optimal, Overloaded
}

public class WorkloadReportSummaryDto
{
    public int TotalEmployees { get; set; }
    public int Underutilized { get; set; }
    public int Optimal { get; set; }
    public int Overloaded { get; set; }
    public decimal AverageAllocation { get; set; }
}

// ============ Export Options ============

public class ExportRequestDto
{
    public string ReportType { get; set; } = string.Empty;
    public string Format { get; set; } = "Excel"; // Excel, PDF, CSV
    public ReportRequestDto Filters { get; set; } = new();
    public bool IncludeSummary { get; set; } = true;
    public bool IncludeCharts { get; set; } = true;
}

public class ExportResultDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] FileData { get; set; } = Array.Empty<byte>();
    public long FileSizeBytes { get; set; }
}

// ============ Chart Data ============

public class ChartDataDto
{
    public string ChartType { get; set; } = string.Empty; // Line, Bar, Pie, Doughnut
    public string Title { get; set; } = string.Empty;
    public List<string> Labels { get; set; } = new();
    public List<ChartDatasetDto> Datasets { get; set; } = new();
}

public class ChartDatasetDto
{
    public string Label { get; set; } = string.Empty;
    public List<decimal> Data { get; set; } = new();
    public string BackgroundColor { get; set; } = string.Empty;
    public string BorderColor { get; set; } = string.Empty;
}

// ============ Custom Report Builder ============

public class CustomReportDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DataSource { get; set; } = string.Empty; // Attendance, Leave, Project, Cost
    public List<string> SelectedFields { get; set; } = new();
    public List<ReportFilterDto> Filters { get; set; } = new();
    public List<ReportGroupingDto> Groupings { get; set; } = new();
    public List<ReportSortingDto> Sortings { get; set; } = new();
    public int CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsPublic { get; set; }
}

public class ReportFilterDto
{
    public string FieldName { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty; // Equals, NotEquals, GreaterThan, LessThan, Contains, Between
    public string Value { get; set; } = string.Empty;
}

public class ReportGroupingDto
{
    public string FieldName { get; set; } = string.Empty;
    public string AggregateFunction { get; set; } = string.Empty; // Sum, Avg, Count, Min, Max
}

public class ReportSortingDto
{
    public string FieldName { get; set; } = string.Empty;
    public string Direction { get; set; } = "ASC"; // ASC, DESC
}
