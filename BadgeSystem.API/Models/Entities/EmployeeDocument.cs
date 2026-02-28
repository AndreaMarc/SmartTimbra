namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Employee document with GDPR compliance features
/// Stores contracts, certifications, personal documents, etc.
/// </summary>
public class EmployeeDocument
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int DocumentCategoryId { get; set; }
    public DocumentCategory Category { get; set; } = null!;

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    // File storage
    public string FileName { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public string FilePath { get; set; } = string.Empty; // Physical or cloud storage path
    public string? ContentType { get; set; }

    // Document metadata
    public DateTime? IssueDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? IssuingAuthority { get; set; }
    public string? DocumentNumber { get; set; }

    // Status and visibility
    public string Status { get; set; } = "Active"; // Active, Expired, Revoked, Archived
    public bool IsConfidential { get; set; } = false;
    public bool RequiresReview { get; set; } = false;
    public DateTime? NextReviewDate { get; set; }

    // GDPR compliance
    public bool IsPersonalData { get; set; } = false;
    public bool RequiresConsent { get; set; } = false;
    public DateTime? ConsentGrantedDate { get; set; }
    public DateTime? DataRetentionUntil { get; set; }
    public string? DataProcessingPurpose { get; set; }

    // Version control
    public int Version { get; set; } = 1;
    public int? PreviousVersionId { get; set; }
    public EmployeeDocument? PreviousVersion { get; set; }

    // Audit fields
    public int? UploadedByUserId { get; set; }
    public User? UploadedBy { get; set; }

    public DateTime UploadedAt { get; set; }
    public DateTime? LastAccessedAt { get; set; }

    public int? LastModifiedByUserId { get; set; }
    public DateTime? LastModifiedAt { get; set; }

    // Approval workflow
    public bool RequiresApproval { get; set; } = false;
    public string? ApprovalStatus { get; set; } // Pending, Approved, Rejected
    public int? ApprovedByUserId { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? ApprovalNotes { get; set; }

    // Notes and tags
    public string? Notes { get; set; }
    public string? Tags { get; set; } // Comma-separated tags

    // Document Linking - NEW: Link documents to specific entities
    /// <summary>
    /// Optional link to a certification (e.g., certificate PDF, supporting documents)
    /// </summary>
    public int? CertificationId { get; set; }
    public EmployeeCertification? Certification { get; set; }

    /// <summary>
    /// Optional link to a PPE assignment (e.g., delivery receipt, acknowledgment form)
    /// </summary>
    public int? PPEAssignmentId { get; set; }
    public PPEAssignment? PPEAssignment { get; set; }

    /// <summary>
    /// Optional explicit assignment to a user (for documents assigned TO someone vs owned BY someone)
    /// Useful for: assignment letters, notifications, documents for review
    /// </summary>
    public int? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    // Computed properties
    public bool IsExpired => ExpiryDate.HasValue && ExpiryDate.Value.Date < DateTime.Today;
    public bool IsExpiringSoon => ExpiryDate.HasValue &&
                                  ExpiryDate.Value.Date > DateTime.Today &&
                                  ExpiryDate.Value.Date <= DateTime.Today.AddDays(30);
}
