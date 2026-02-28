using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/report")]
[Authorize(Roles = "Admin,Manager")]
public class ReportController : BaseApiController
{
    private readonly ReportService _reportService;
    private readonly ExportService _exportService;
    private readonly ILogger<ReportController> _logger;

    public ReportController(
        ReportService reportService,
        ExportService exportService,
        ILogger<ReportController> logger)
    {
        _reportService = reportService;
        _exportService = exportService;
        _logger = logger;
    }

    // ============ Executive Dashboard ============

    [HttpGet("dashboard")]
    public async Task<ActionResult<ExecutiveDashboardDto>> GetExecutiveDashboard()
    {
        return await ExecuteAsync(() => _reportService.GetExecutiveDashboardAsync());
    }

    // ============ Report Generation ============

    [HttpPost("attendance")]
    public async Task<ActionResult<AttendanceReportDto>> GetAttendanceReport([FromBody] ReportRequestDto request)
    {
        return await ExecuteAsync(() => _reportService.GetAttendanceReportAsync(request));
    }

    [HttpPost("leave")]
    public async Task<ActionResult<LeaveReportDto>> GetLeaveReport([FromBody] ReportRequestDto request)
    {
        return await ExecuteAsync(() => _reportService.GetLeaveReportAsync(request));
    }

    [HttpPost("project")]
    public async Task<ActionResult<ProjectReportDto>> GetProjectReport([FromBody] ReportRequestDto request)
    {
        return await ExecuteAsync(() => _reportService.GetProjectReportAsync(request));
    }

    [HttpPost("workload")]
    public async Task<ActionResult<WorkloadReportDto>> GetWorkloadReport([FromBody] ReportRequestDto request)
    {
        return await ExecuteAsync(() => _reportService.GetWorkloadReportAsync(request));
    }

    // ============ Chart Data ============

    [HttpPost("chart/{chartType}")]
    public async Task<ActionResult<ChartDataDto>> GetChartData(string chartType, [FromBody] ReportRequestDto request)
    {
        return await ExecuteAsync(() => _reportService.GetChartDataAsync(chartType, request));
    }

    // ============ Export Endpoints ============

    [HttpPost("export")]
    public async Task<ActionResult> ExportReport([FromBody] ExportRequestDto request)
    {
        object reportData = request.ReportType.ToLower() switch
        {
            "attendance" => await _reportService.GetAttendanceReportAsync(request.Filters),
            "leave" => await _reportService.GetLeaveReportAsync(request.Filters),
            "project" => await _reportService.GetProjectReportAsync(request.Filters),
            "workload" => await _reportService.GetWorkloadReportAsync(request.Filters),
            _ => throw new ArgumentException($"Unknown report type: {request.ReportType}")
        };

        var result = await _exportService.ExportReportAsync(request, reportData);
        return File(result.FileData, result.ContentType, result.FileName);
    }

    [HttpPost("export/attendance")]
    public async Task<ActionResult> ExportAttendanceReport([FromBody] ExportRequestDto request)
    {
        var report = await _reportService.GetAttendanceReportAsync(request.Filters);
        var result = await _exportService.ExportReportAsync(request, report);
        return File(result.FileData, result.ContentType, result.FileName);
    }

    [HttpPost("export/leave")]
    public async Task<ActionResult> ExportLeaveReport([FromBody] ExportRequestDto request)
    {
        var report = await _reportService.GetLeaveReportAsync(request.Filters);
        var result = await _exportService.ExportReportAsync(request, report);
        return File(result.FileData, result.ContentType, result.FileName);
    }

    [HttpPost("export/project")]
    public async Task<ActionResult> ExportProjectReport([FromBody] ExportRequestDto request)
    {
        var report = await _reportService.GetProjectReportAsync(request.Filters);
        var result = await _exportService.ExportReportAsync(request, report);
        return File(result.FileData, result.ContentType, result.FileName);
    }

    [HttpPost("export/workload")]
    public async Task<ActionResult> ExportWorkloadReport([FromBody] ExportRequestDto request)
    {
        var report = await _reportService.GetWorkloadReportAsync(request.Filters);
        var result = await _exportService.ExportReportAsync(request, report);
        return File(result.FileData, result.ContentType, result.FileName);
    }

    // ============ Report Definitions ============

    [HttpGet("definitions")]
    public ActionResult<List<ReportDefinitionDto>> GetReportDefinitions()
    {
        var definitions = new List<ReportDefinitionDto>
        {
            new()
            {
                ReportType = "Attendance",
                Title = "Attendance Report",
                Description = "Detailed attendance tracking with presence, absences, and overtime",
                AvailableFilters = new List<string> { "StartDate", "EndDate", "DepartmentId", "UserId" },
                AvailableExportFormats = new List<string> { "Excel", "PDF", "CSV" }
            },
            new()
            {
                ReportType = "Leave",
                Title = "Leave Report",
                Description = "Leave requests and balance tracking",
                AvailableFilters = new List<string> { "StartDate", "EndDate", "DepartmentId", "UserId", "Status" },
                AvailableExportFormats = new List<string> { "Excel", "PDF", "CSV" }
            },
            new()
            {
                ReportType = "Project",
                Title = "Project Report",
                Description = "Project progress, budget tracking, and cost analysis",
                AvailableFilters = new List<string> { "ProjectId", "Status", "ClientName" },
                AvailableExportFormats = new List<string> { "Excel", "PDF", "CSV" }
            },
            new()
            {
                ReportType = "Workload",
                Title = "Workload Analysis Report",
                Description = "Employee workload distribution and capacity planning",
                AvailableFilters = new List<string> { "StartDate", "EndDate", "DepartmentId", "Status" },
                AvailableExportFormats = new List<string> { "Excel", "PDF", "CSV" }
            }
        };

        return Ok(definitions);
    }

    // ============ Available Charts ============

    [HttpGet("charts")]
    public ActionResult<List<string>> GetAvailableCharts()
    {
        var charts = new List<string>
        {
            "attendance_trend",
            "leave_by_type",
            "project_budget",
            "department_attendance"
        };

        return Ok(charts);
    }
}
