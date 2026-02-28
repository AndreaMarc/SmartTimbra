namespace BadgeSystem.API.Models.DTOs;

public class CertificationTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool RequiresRenewal { get; set; }
    public int? ValidityMonths { get; set; }
    public int AlertDaysBeforeExpiry { get; set; }
    public bool IsMandatory { get; set; }
    public string? IssuingAuthority { get; set; }
    public bool RequiresDocument { get; set; }
    public bool IsActive { get; set; }
    public int TotalCertificationsCount { get; set; }
    public int ValidCertificationsCount { get; set; }
    public int ExpiredCertificationsCount { get; set; }
}

public class EmployeeCertificationDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public int CertificationTypeId { get; set; }
    public string CertificationTypeName { get; set; } = string.Empty;
    public string CertificationCategory { get; set; } = string.Empty;
    public string? CertificateNumber { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? IssuedBy { get; set; }
    public bool HasDocument { get; set; }
    public string? DocumentFileName { get; set; }
    public string? Grade { get; set; }
    public string? Notes { get; set; }
    public bool SendRenewalReminder { get; set; }
    public int? DaysUntilExpiry { get; set; }
    public bool IsExpiringSoon { get; set; }
    public bool IsExpired { get; set; }
    public int? RenewedFromId { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateCertificationTypeDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool RequiresRenewal { get; set; } = true;
    public int? ValidityMonths { get; set; }
    public int AlertDaysBeforeExpiry { get; set; } = 30;
    public bool IsMandatory { get; set; }
    public string? IssuingAuthority { get; set; }
    public bool RequiresDocument { get; set; } = true;
}

public class UpdateCertificationTypeDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool RequiresRenewal { get; set; }
    public int? ValidityMonths { get; set; }
    public int AlertDaysBeforeExpiry { get; set; }
    public bool IsMandatory { get; set; }
    public string? IssuingAuthority { get; set; }
    public bool RequiresDocument { get; set; }
    public bool IsActive { get; set; }
}

public class CreateEmployeeCertificationDto
{
    public int UserId { get; set; }
    public int CertificationTypeId { get; set; }
    public string? CertificateNumber { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? IssuedBy { get; set; }
    public string? Grade { get; set; }
    public string? Notes { get; set; }
    public bool SendRenewalReminder { get; set; } = true;
    public int? RenewedFromId { get; set; }
}

public class UpdateEmployeeCertificationDto
{
    public string? CertificateNumber { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? IssuedBy { get; set; }
    public string? Grade { get; set; }
    public string? Notes { get; set; }
    public bool SendRenewalReminder { get; set; }
}

public class CertificationDashboardDto
{
    public int TotalTypes { get; set; }
    public int TotalCertifications { get; set; }
    public int ValidCertifications { get; set; }
    public int ExpiredCertifications { get; set; }
    public int ExpiringCertifications { get; set; }
    public int PendingRenewals { get; set; }
    public List<EmployeeCertificationDto> ExpiringCertificationsList { get; set; } = new();
    public List<EmployeeCertificationDto> ExpiredCertificationsList { get; set; } = new();
    public List<CertificationComplianceDto> ComplianceByDepartment { get; set; } = new();
}

public class CertificationComplianceDto
{
    public int? DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int TotalEmployees { get; set; }
    public int EmployeesWithExpiredCerts { get; set; }
    public int EmployeesWithExpiringSoon { get; set; }
    public decimal CompliancePercentage { get; set; }
}

public class DocumentUploadResponseDto
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string MimeType { get; set; } = string.Empty;
}
