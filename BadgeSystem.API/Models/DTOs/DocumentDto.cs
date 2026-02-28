namespace BadgeSystem.API.Models.DTOs;

/// <summary>
/// DTOs for Document Management Module with GDPR compliance
/// </summary>

// ============ Document Category DTOs ============

public class DocumentCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Icon { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool RequiresExpiry { get; set; }
    public bool RequiresApproval { get; set; }
    public bool IsConfidentialByDefault { get; set; }
    public bool IsPersonalDataCategory { get; set; }
    public int? DefaultRetentionYears { get; set; }
    public string? AllowedExtensions { get; set; }
    public long? MaxFileSizeBytes { get; set; }
    public int DisplayOrder { get; set; }
    public int DocumentCount { get; set; }
}

public class CreateDocumentCategoryDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Icon { get; set; } = "📄";
    public string Color { get; set; } = "#3b82f6";
    public bool RequiresExpiry { get; set; } = false;
    public bool RequiresApproval { get; set; } = false;
    public bool IsConfidentialByDefault { get; set; } = false;
    public bool IsPersonalDataCategory { get; set; } = false;
    public int? DefaultRetentionYears { get; set; }
    public string? AllowedExtensions { get; set; }
    public long? MaxFileSizeBytes { get; set; }
    public int DisplayOrder { get; set; } = 0;
}

public class UpdateDocumentCategoryDto : CreateDocumentCategoryDto
{
    public bool IsActive { get; set; } = true;
}

// ============ Employee Document DTOs ============

public class EmployeeDocumentDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int DocumentCategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryIcon { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FileSizeFormatted { get; set; } = string.Empty;
    public string? ContentType { get; set; }

    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? IssuingAuthority { get; set; }
    public string? DocumentNumber { get; set; }

    public string Status { get; set; } = string.Empty;
    public bool IsConfidential { get; set; }
    public bool RequiresReview { get; set; }
    public DateTime? NextReviewDate { get; set; }

    public bool IsPersonalData { get; set; }
    public bool RequiresConsent { get; set; }
    public DateTime? ConsentGrantedDate { get; set; }
    public DateTime? DataRetentionUntil { get; set; }
    public string? DataProcessingPurpose { get; set; }

    public int Version { get; set; }
    public int? PreviousVersionId { get; set; }

    public int? UploadedByUserId { get; set; }
    public string UploadedByName { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public DateTime? LastAccessedAt { get; set; }
    public DateTime? LastModifiedAt { get; set; }

    public bool RequiresApproval { get; set; }
    public string? ApprovalStatus { get; set; }
    public int? ApprovedByUserId { get; set; }
    public string? ApprovedByName { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? ApprovalNotes { get; set; }

    public string? Notes { get; set; }
    public string? Tags { get; set; }

    public bool IsExpired { get; set; }
    public bool IsExpiringSoon { get; set; }
}

public class CreateEmployeeDocumentDto
{
    public int UserId { get; set; }
    public int DocumentCategoryId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? IssuingAuthority { get; set; }
    public string? DocumentNumber { get; set; }

    public bool IsConfidential { get; set; } = false;
    public bool RequiresReview { get; set; } = false;
    public DateTime? NextReviewDate { get; set; }

    public bool IsPersonalData { get; set; } = false;
    public bool RequiresConsent { get; set; } = false;
    public DateTime? ConsentGrantedDate { get; set; }
    public DateTime? DataRetentionUntil { get; set; }
    public string? DataProcessingPurpose { get; set; }

    public string? Notes { get; set; }
    public string? Tags { get; set; }

    // File info will come from multipart form upload
}

public class UpdateEmployeeDocumentDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DocumentCategoryId { get; set; }

    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? IssuingAuthority { get; set; }
    public string? DocumentNumber { get; set; }

    public string Status { get; set; } = "Active";
    public bool IsConfidential { get; set; }
    public bool RequiresReview { get; set; }
    public DateTime? NextReviewDate { get; set; }

    public string? Notes { get; set; }
    public string? Tags { get; set; }
}

public class ApproveDocumentDto
{
    public string? ApprovalNotes { get; set; }
}

public class RejectDocumentDto
{
    public string RejectionReason { get; set; } = string.Empty;
}

public class GrantConsentDto
{
    public DateTime ConsentGrantedDate { get; set; }
    public string DataProcessingPurpose { get; set; } = string.Empty;
    public DateTime? DataRetentionUntil { get; set; }
}

// ============ Dashboard and Statistics ============

public class DocumentDashboardDto
{
    public int TotalDocuments { get; set; }
    public int ActiveDocuments { get; set; }
    public int ExpiredDocuments { get; set; }
    public int ExpiringSoonCount { get; set; }
    public int PendingApprovalCount { get; set; }
    public int RequiresReviewCount { get; set; }
    public int ConfidentialDocuments { get; set; }
    public long TotalStorageBytes { get; set; }
    public string TotalStorageFormatted { get; set; } = string.Empty;

    public List<DocumentCategoryStatsDto> CategoryStats { get; set; } = new();
    public List<EmployeeDocumentDto> ExpiringDocuments { get; set; } = new();
    public List<EmployeeDocumentDto> PendingApprovals { get; set; } = new();
    public List<EmployeeDocumentDto> RecentUploads { get; set; } = new();
}

public class DocumentCategoryStatsDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryIcon { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = string.Empty;
    public int DocumentCount { get; set; }
    public int ExpiredCount { get; set; }
    public long TotalSizeBytes { get; set; }
}

public class EmployeeDocumentStatsDto
{
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public int TotalDocuments { get; set; }
    public int ExpiredDocuments { get; set; }
    public int ExpiringSoon { get; set; }
    public int PendingApproval { get; set; }
    public DateTime? LastUploadDate { get; set; }
}

// ============ Search and Filter ============

public class DocumentSearchDto
{
    public int? UserId { get; set; }
    public int? CategoryId { get; set; }
    public string? Status { get; set; }
    public string? SearchTerm { get; set; }
    public bool? IsExpired { get; set; }
    public bool? IsExpiringSoon { get; set; }
    public bool? RequiresApproval { get; set; }
    public bool? IsConfidential { get; set; }
    public DateTime? ExpiryDateFrom { get; set; }
    public DateTime? ExpiryDateTo { get; set; }
    public DateTime? UploadedFrom { get; set; }
    public DateTime? UploadedTo { get; set; }
    public string? Tags { get; set; }

    // NEW: Document linking filters
    public int? UploadedByUserId { get; set; }
    public int? AssignedToUserId { get; set; }
    public int? CertificationId { get; set; }
    public int? PPEAssignmentId { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 50;
}

public class DocumentSearchResultDto
{
    public List<EmployeeDocumentDto> Documents { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

// ============ File Upload/Download ============

public class DocumentUploadResultDto
{
    public int DocumentId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
}

public class DocumentDownloadDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] FileData { get; set; } = Array.Empty<byte>();
}

// ============ GDPR Compliance ============

public class GdprComplianceDto
{
    public int TotalPersonalDataDocuments { get; set; }
    public int DocumentsWithConsent { get; set; }
    public int DocumentsWithoutConsent { get; set; }
    public int DocumentsNearingRetention { get; set; }
    public int DocumentsPastRetention { get; set; }
    public List<DocumentRetentionAlertDto> RetentionAlerts { get; set; } = new();
}

public class DocumentRetentionAlertDto
{
    public int DocumentId { get; set; }
    public string DocumentTitle { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime? DataRetentionUntil { get; set; }
    public int DaysUntilDeletion { get; set; }
    public string AlertLevel { get; set; } = string.Empty; // Warning, Critical
}

public class DataDeletionRequestDto
{
    public int UserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool DeleteAllDocuments { get; set; } = true;
    public List<int>? DocumentIds { get; set; }
}

public class DataExportRequestDto
{
    public int UserId { get; set; }
    public bool IncludePersonalDataOnly { get; set; } = false;
}

// ============ Audit Log ============

public class DocumentAuditLogDto
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public string Action { get; set; } = string.Empty; // Upload, Download, Update, Delete, View, Approve, Reject
    public int PerformedByUserId { get; set; }
    public string PerformedByName { get; set; } = string.Empty;
    public DateTime PerformedAt { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
}
