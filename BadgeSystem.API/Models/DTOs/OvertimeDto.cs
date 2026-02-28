namespace BadgeSystem.API.Models.DTOs;

public class OvertimeRecordDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public int ExpectedMinutes { get; set; }
    public int ActualMinutes { get; set; }
    public int OvertimeMinutes { get; set; }
    public decimal OvertimeHours { get; set; }
    public bool IsApproved { get; set; }
    public int? ApprovedById { get; set; }
    public string? ApprovedByName { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CalculateOvertimeRequest
{
    public int UserId { get; set; }
    public DateTime Date { get; set; }
}

public class CalculateOvertimeBatchRequest
{
    public List<int>? UserIds { get; set; } // Null = all users
    public int? DepartmentId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}

public class ApproveOvertimeRequest
{
    public List<int> OvertimeRecordIds { get; set; } = new List<int>();
    public string? Notes { get; set; }
}

public class OvertimeSummaryDto
{
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public int TotalOvertimeMinutes { get; set; }
    public decimal TotalOvertimeHours { get; set; }
    public int ApprovedOvertimeMinutes { get; set; }
    public int PendingOvertimeMinutes { get; set; }
    public int RecordCount { get; set; }
}
