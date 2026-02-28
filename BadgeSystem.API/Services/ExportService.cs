using BadgeSystem.API.Models.DTOs;
using System.Text;

namespace BadgeSystem.API.Services;

/// <summary>
/// Service for exporting reports to various formats (Excel, PDF, CSV)
/// Note: This is a simplified implementation. For production use:
/// - Excel: Use ClosedXML or EPPlus libraries
/// - PDF: Use iTextSharp or PdfSharp libraries
/// </summary>
public class ExportService
{
    private readonly ILogger<ExportService> _logger;

    public ExportService(ILogger<ExportService> logger)
    {
        _logger = logger;
    }

    // ============ Main Export Method ============

    public async Task<ExportResultDto> ExportReportAsync(ExportRequestDto request, object reportData)
    {
        return request.Format.ToLower() switch
        {
            "excel" => await ExportToExcelAsync(request, reportData),
            "pdf" => await ExportToPdfAsync(request, reportData),
            "csv" => await ExportToCsvAsync(request, reportData),
            _ => throw new ArgumentException($"Unsupported export format: {request.Format}")
        };
    }

    // ============ Excel Export ============

    private async Task<ExportResultDto> ExportToExcelAsync(ExportRequestDto request, object reportData)
    {
        // Simplified implementation - returns CSV format
        // In production, use ClosedXML or EPPlus for real Excel files
        _logger.LogInformation("Exporting to Excel format (simplified as CSV)");

        var csvData = await GenerateCsvDataAsync(reportData);
        var bytes = Encoding.UTF8.GetBytes(csvData);

        return new ExportResultDto
        {
            FileName = $"{request.ReportType}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            ContentType = "text/csv",
            FileData = bytes,
            FileSizeBytes = bytes.Length
        };
    }

    // ============ PDF Export ============

    private async Task<ExportResultDto> ExportToPdfAsync(ExportRequestDto request, object reportData)
    {
        // Simplified implementation - returns HTML that can be converted to PDF
        // In production, use iTextSharp or PdfSharp
        _logger.LogInformation("Exporting to PDF format (simplified as HTML)");

        var htmlData = await GenerateHtmlDataAsync(request, reportData);
        var bytes = Encoding.UTF8.GetBytes(htmlData);

        return new ExportResultDto
        {
            FileName = $"{request.ReportType}_{DateTime.Now:yyyyMMdd_HHmmss}.html",
            ContentType = "text/html",
            FileData = bytes,
            FileSizeBytes = bytes.Length
        };
    }

    // ============ CSV Export ============

    private async Task<ExportResultDto> ExportToCsvAsync(ExportRequestDto request, object reportData)
    {
        _logger.LogInformation("Exporting to CSV format");

        var csvData = await GenerateCsvDataAsync(reportData);
        var bytes = Encoding.UTF8.GetBytes(csvData);

        return new ExportResultDto
        {
            FileName = $"{request.ReportType}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            ContentType = "text/csv",
            FileData = bytes,
            FileSizeBytes = bytes.Length
        };
    }

    // ============ CSV Generation ============

    private Task<string> GenerateCsvDataAsync(object reportData)
    {
        var csv = new StringBuilder();

        switch (reportData)
        {
            case AttendanceReportDto attendanceReport:
                csv.AppendLine("Employee Name,Department,Total Days,Present Days,Absent Days,Leave Days,Attendance Rate %,Total Hours,Overtime Hours");
                foreach (var row in attendanceReport.Rows)
                {
                    csv.AppendLine($"{EscapeCsv(row.EmployeeName)},{EscapeCsv(row.Department)},{row.TotalDays},{row.PresentDays},{row.AbsentDays},{row.LeaveDays},{row.AttendanceRate},{row.TotalHours},{row.OvertimeHours}");
                }
                if (attendanceReport.Summary != null)
                {
                    csv.AppendLine();
                    csv.AppendLine("SUMMARY");
                    csv.AppendLine($"Total Employees,{attendanceReport.Summary.TotalEmployees}");
                    csv.AppendLine($"Average Attendance Rate,{attendanceReport.Summary.AverageAttendanceRate}%");
                    csv.AppendLine($"Total Hours,{attendanceReport.Summary.TotalHours}");
                    csv.AppendLine($"Total Overtime,{attendanceReport.Summary.TotalOvertimeHours}");
                }
                break;

            case LeaveReportDto leaveReport:
                csv.AppendLine("Employee Name,Department,Leave Type,Start Date,End Date,Days,Status");
                foreach (var row in leaveReport.Rows)
                {
                    csv.AppendLine($"{EscapeCsv(row.EmployeeName)},{EscapeCsv(row.Department)},{EscapeCsv(row.LeaveType)},{row.StartDate:yyyy-MM-dd},{row.EndDate:yyyy-MM-dd},{row.Days},{row.Status}");
                }
                if (leaveReport.Summary != null)
                {
                    csv.AppendLine();
                    csv.AppendLine("SUMMARY");
                    csv.AppendLine($"Total Requests,{leaveReport.Summary.TotalRequests}");
                    csv.AppendLine($"Total Days,{leaveReport.Summary.TotalDays}");
                }
                break;

            case ProjectReportDto projectReport:
                csv.AppendLine("Project Code,Project Name,Client,Status,Budget Hours,Actual Hours,Hours Variance,Budget Amount,Actual Cost,Cost Variance,Progress %");
                foreach (var row in projectReport.Rows)
                {
                    csv.AppendLine($"{EscapeCsv(row.ProjectCode)},{EscapeCsv(row.ProjectName)},{EscapeCsv(row.ClientName)},{row.Status},{row.BudgetHours},{row.ActualHours},{row.HoursVariance},{row.BudgetAmount},{row.ActualCost},{row.CostVariance},{row.ProgressPercentage}");
                }
                if (projectReport.Summary != null)
                {
                    csv.AppendLine();
                    csv.AppendLine("SUMMARY");
                    csv.AppendLine($"Total Projects,{projectReport.Summary.TotalProjects}");
                    csv.AppendLine($"Total Budget,{projectReport.Summary.TotalBudgetAmount}");
                    csv.AppendLine($"Total Actual Cost,{projectReport.Summary.TotalActualCost}");
                    csv.AppendLine($"On Budget,{projectReport.Summary.OnBudgetCount}");
                    csv.AppendLine($"Over Budget,{projectReport.Summary.OverBudgetCount}");
                }
                break;

            case WorkloadReportDto workloadReport:
                csv.AppendLine("Employee Name,Department,Active Projects,Allocated Hours,Actual Hours,Allocation %,Status");
                foreach (var row in workloadReport.Rows)
                {
                    csv.AppendLine($"{EscapeCsv(row.EmployeeName)},{EscapeCsv(row.Department)},{row.ActiveProjects},{row.TotalAllocatedHours},{row.ActualHoursWorked},{row.AllocationPercentage},{row.WorkloadStatus}");
                }
                if (workloadReport.Summary != null)
                {
                    csv.AppendLine();
                    csv.AppendLine("SUMMARY");
                    csv.AppendLine($"Total Employees,{workloadReport.Summary.TotalEmployees}");
                    csv.AppendLine($"Underutilized,{workloadReport.Summary.Underutilized}");
                    csv.AppendLine($"Optimal,{workloadReport.Summary.Optimal}");
                    csv.AppendLine($"Overloaded,{workloadReport.Summary.Overloaded}");
                }
                break;

            default:
                throw new ArgumentException($"Unsupported report type for CSV export: {reportData.GetType().Name}");
        }

        return Task.FromResult(csv.ToString());
    }

    // ============ HTML Generation ============

    private Task<string> GenerateHtmlDataAsync(ExportRequestDto request, object reportData)
    {
        var html = new StringBuilder();

        html.AppendLine("<!DOCTYPE html>");
        html.AppendLine("<html>");
        html.AppendLine("<head>");
        html.AppendLine("<meta charset='UTF-8'>");
        html.AppendLine($"<title>{request.ReportType} Report</title>");
        html.AppendLine("<style>");
        html.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
        html.AppendLine("h1 { color: #333; }");
        html.AppendLine("table { border-collapse: collapse; width: 100%; margin-top: 20px; }");
        html.AppendLine("th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }");
        html.AppendLine("th { background-color: #3b82f6; color: white; }");
        html.AppendLine("tr:nth-child(even) { background-color: #f2f2f2; }");
        html.AppendLine(".summary { margin-top: 30px; padding: 15px; background-color: #f0f9ff; border-left: 4px solid #3b82f6; }");
        html.AppendLine("</style>");
        html.AppendLine("</head>");
        html.AppendLine("<body>");
        html.AppendLine($"<h1>{request.ReportType} Report</h1>");
        html.AppendLine($"<p>Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>");
        html.AppendLine($"<p>Period: {request.Filters.StartDate:yyyy-MM-dd} to {request.Filters.EndDate:yyyy-MM-dd}</p>");

        switch (reportData)
        {
            case AttendanceReportDto attendanceReport:
                html.AppendLine("<table>");
                html.AppendLine("<tr><th>Employee</th><th>Department</th><th>Total Days</th><th>Present</th><th>Absent</th><th>Leave</th><th>Attendance %</th><th>Hours</th><th>Overtime</th></tr>");
                foreach (var row in attendanceReport.Rows)
                {
                    html.AppendLine($"<tr><td>{row.EmployeeName}</td><td>{row.Department}</td><td>{row.TotalDays}</td><td>{row.PresentDays}</td><td>{row.AbsentDays}</td><td>{row.LeaveDays}</td><td>{row.AttendanceRate}%</td><td>{row.TotalHours}</td><td>{row.OvertimeHours}</td></tr>");
                }
                html.AppendLine("</table>");
                if (attendanceReport.Summary != null)
                {
                    html.AppendLine("<div class='summary'>");
                    html.AppendLine("<h2>Summary</h2>");
                    html.AppendLine($"<p>Total Employees: {attendanceReport.Summary.TotalEmployees}</p>");
                    html.AppendLine($"<p>Average Attendance: {attendanceReport.Summary.AverageAttendanceRate}%</p>");
                    html.AppendLine($"<p>Total Hours: {attendanceReport.Summary.TotalHours}</p>");
                    html.AppendLine($"<p>Total Overtime: {attendanceReport.Summary.TotalOvertimeHours}</p>");
                    html.AppendLine("</div>");
                }
                break;

            case LeaveReportDto leaveReport:
                html.AppendLine("<table>");
                html.AppendLine("<tr><th>Employee</th><th>Department</th><th>Leave Type</th><th>Start Date</th><th>End Date</th><th>Days</th><th>Status</th></tr>");
                foreach (var row in leaveReport.Rows)
                {
                    html.AppendLine($"<tr><td>{row.EmployeeName}</td><td>{row.Department}</td><td>{row.LeaveType}</td><td>{row.StartDate:yyyy-MM-dd}</td><td>{row.EndDate:yyyy-MM-dd}</td><td>{row.Days}</td><td>{row.Status}</td></tr>");
                }
                html.AppendLine("</table>");
                if (leaveReport.Summary != null)
                {
                    html.AppendLine("<div class='summary'>");
                    html.AppendLine("<h2>Summary</h2>");
                    html.AppendLine($"<p>Total Requests: {leaveReport.Summary.TotalRequests}</p>");
                    html.AppendLine($"<p>Total Days: {leaveReport.Summary.TotalDays}</p>");
                    html.AppendLine("</div>");
                }
                break;

            case ProjectReportDto projectReport:
                html.AppendLine("<table>");
                html.AppendLine("<tr><th>Code</th><th>Project</th><th>Client</th><th>Status</th><th>Budget Hrs</th><th>Actual Hrs</th><th>Budget €</th><th>Actual €</th><th>Progress %</th></tr>");
                foreach (var row in projectReport.Rows)
                {
                    html.AppendLine($"<tr><td>{row.ProjectCode}</td><td>{row.ProjectName}</td><td>{row.ClientName}</td><td>{row.Status}</td><td>{row.BudgetHours}</td><td>{row.ActualHours}</td><td>{row.BudgetAmount}</td><td>{row.ActualCost}</td><td>{row.ProgressPercentage}%</td></tr>");
                }
                html.AppendLine("</table>");
                if (projectReport.Summary != null)
                {
                    html.AppendLine("<div class='summary'>");
                    html.AppendLine("<h2>Summary</h2>");
                    html.AppendLine($"<p>Total Projects: {projectReport.Summary.TotalProjects}</p>");
                    html.AppendLine($"<p>Total Budget: €{projectReport.Summary.TotalBudgetAmount}</p>");
                    html.AppendLine($"<p>Total Actual: €{projectReport.Summary.TotalActualCost}</p>");
                    html.AppendLine($"<p>On Budget: {projectReport.Summary.OnBudgetCount} | Over Budget: {projectReport.Summary.OverBudgetCount}</p>");
                    html.AppendLine("</div>");
                }
                break;

            case WorkloadReportDto workloadReport:
                html.AppendLine("<table>");
                html.AppendLine("<tr><th>Employee</th><th>Department</th><th>Projects</th><th>Allocated</th><th>Actual</th><th>Allocation %</th><th>Status</th></tr>");
                foreach (var row in workloadReport.Rows)
                {
                    html.AppendLine($"<tr><td>{row.EmployeeName}</td><td>{row.Department}</td><td>{row.ActiveProjects}</td><td>{row.TotalAllocatedHours}</td><td>{row.ActualHoursWorked}</td><td>{row.AllocationPercentage}%</td><td>{row.WorkloadStatus}</td></tr>");
                }
                html.AppendLine("</table>");
                if (workloadReport.Summary != null)
                {
                    html.AppendLine("<div class='summary'>");
                    html.AppendLine("<h2>Summary</h2>");
                    html.AppendLine($"<p>Total Employees: {workloadReport.Summary.TotalEmployees}</p>");
                    html.AppendLine($"<p>Underutilized: {workloadReport.Summary.Underutilized}</p>");
                    html.AppendLine($"<p>Optimal: {workloadReport.Summary.Optimal}</p>");
                    html.AppendLine($"<p>Overloaded: {workloadReport.Summary.Overloaded}</p>");
                    html.AppendLine("</div>");
                }
                break;
        }

        html.AppendLine("</body>");
        html.AppendLine("</html>");

        return Task.FromResult(html.ToString());
    }

    // ============ Utilities ============

    private string EscapeCsv(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;

        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}
