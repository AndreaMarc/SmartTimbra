namespace BadgeSystem.API.Models.Entities;

/// <summary>
/// Document category for organizing employee documents
/// Examples: Contracts, Certificates, ID Documents, Training Records, etc.
/// </summary>
public class DocumentCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Icon { get; set; } = "📄"; // Emoji or icon class
    public string Color { get; set; } = "#3b82f6";

    // Category settings
    public bool IsActive { get; set; } = true;
    public bool RequiresExpiry { get; set; } = false; // Force expiry date for this category
    public bool RequiresApproval { get; set; } = false;
    public bool IsConfidentialByDefault { get; set; } = false;

    // GDPR settings
    public bool IsPersonalDataCategory { get; set; } = false;
    public int? DefaultRetentionYears { get; set; }

    // Allowed file types
    public string? AllowedExtensions { get; set; } // Comma-separated: .pdf,.docx,.jpg
    public long? MaxFileSizeBytes { get; set; }

    // Ordering
    public int DisplayOrder { get; set; } = 0;

    // Audit
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Navigation
    public ICollection<EmployeeDocument> Documents { get; set; } = new List<EmployeeDocument>();
}
