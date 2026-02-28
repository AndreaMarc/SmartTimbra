using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

/// <summary>
/// Service for Document Management with GDPR compliance
/// Handles document storage, retrieval, expiry tracking, and data protection
/// </summary>
public class DocumentService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<DocumentService> _logger;
    private readonly string _storagePath;

    public DocumentService(
        ApplicationDbContext context,
        ILogger<DocumentService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _logger = logger;
        _storagePath = configuration["DocumentStorage:Path"] ?? "Documents";

        // Ensure storage directory exists
        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    // ============ Document Categories ============

    public async Task<List<DocumentCategoryDto>> GetAllCategoriesAsync(bool includeInactive = false)
    {
        var query = _context.DocumentCategories.AsQueryable();

        if (!includeInactive)
            query = query.Where(c => c.IsActive);

        var categories = await query
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync();

        return categories.Select(c => new DocumentCategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            Icon = c.Icon,
            Color = c.Color,
            IsActive = c.IsActive,
            RequiresExpiry = c.RequiresExpiry,
            RequiresApproval = c.RequiresApproval,
            IsConfidentialByDefault = c.IsConfidentialByDefault,
            IsPersonalDataCategory = c.IsPersonalDataCategory,
            DefaultRetentionYears = c.DefaultRetentionYears,
            AllowedExtensions = c.AllowedExtensions,
            MaxFileSizeBytes = c.MaxFileSizeBytes,
            DisplayOrder = c.DisplayOrder,
            DocumentCount = c.Documents.Count
        }).ToList();
    }

    public async Task<DocumentCategoryDto?> GetCategoryByIdAsync(int id)
    {
        var category = await _context.DocumentCategories
            .Include(c => c.Documents)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return null;

        return new DocumentCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            Icon = category.Icon,
            Color = category.Color,
            IsActive = category.IsActive,
            RequiresExpiry = category.RequiresExpiry,
            RequiresApproval = category.RequiresApproval,
            IsConfidentialByDefault = category.IsConfidentialByDefault,
            IsPersonalDataCategory = category.IsPersonalDataCategory,
            DefaultRetentionYears = category.DefaultRetentionYears,
            AllowedExtensions = category.AllowedExtensions,
            MaxFileSizeBytes = category.MaxFileSizeBytes,
            DisplayOrder = category.DisplayOrder,
            DocumentCount = category.Documents.Count
        };
    }

    public async Task<DocumentCategoryDto> CreateCategoryAsync(CreateDocumentCategoryDto dto)
    {
        var category = new DocumentCategory
        {
            Name = dto.Name,
            Description = dto.Description,
            Icon = dto.Icon,
            Color = dto.Color,
            RequiresExpiry = dto.RequiresExpiry,
            RequiresApproval = dto.RequiresApproval,
            IsConfidentialByDefault = dto.IsConfidentialByDefault,
            IsPersonalDataCategory = dto.IsPersonalDataCategory,
            DefaultRetentionYears = dto.DefaultRetentionYears,
            AllowedExtensions = dto.AllowedExtensions,
            MaxFileSizeBytes = dto.MaxFileSizeBytes,
            DisplayOrder = dto.DisplayOrder,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.DocumentCategories.Add(category);
        await _context.SaveChangesAsync();

        return (await GetCategoryByIdAsync(category.Id))!;
    }

    public async Task<DocumentCategoryDto?> UpdateCategoryAsync(int id, UpdateDocumentCategoryDto dto)
    {
        var category = await _context.DocumentCategories.FindAsync(id);
        if (category == null) return null;

        category.Name = dto.Name;
        category.Description = dto.Description;
        category.Icon = dto.Icon;
        category.Color = dto.Color;
        category.IsActive = dto.IsActive;
        category.RequiresExpiry = dto.RequiresExpiry;
        category.RequiresApproval = dto.RequiresApproval;
        category.IsConfidentialByDefault = dto.IsConfidentialByDefault;
        category.IsPersonalDataCategory = dto.IsPersonalDataCategory;
        category.DefaultRetentionYears = dto.DefaultRetentionYears;
        category.AllowedExtensions = dto.AllowedExtensions;
        category.MaxFileSizeBytes = dto.MaxFileSizeBytes;
        category.DisplayOrder = dto.DisplayOrder;
        category.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetCategoryByIdAsync(id);
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _context.DocumentCategories
            .Include(c => c.Documents)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null) return false;

        // Cannot delete if has documents
        if (category.Documents.Any())
        {
            throw new InvalidOperationException("Cannot delete category with existing documents");
        }

        _context.DocumentCategories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }

    // ============ Employee Documents ============

    public async Task<DocumentSearchResultDto> SearchDocumentsAsync(DocumentSearchDto search)
    {
        var query = _context.EmployeeDocuments
            .Include(d => d.User)
            .Include(d => d.Category)
            .Include(d => d.UploadedBy)
            .AsQueryable();

        // Apply filters
        if (search.UserId.HasValue)
            query = query.Where(d => d.UserId == search.UserId.Value);

        if (search.CategoryId.HasValue)
            query = query.Where(d => d.DocumentCategoryId == search.CategoryId.Value);

        if (!string.IsNullOrEmpty(search.Status))
            query = query.Where(d => d.Status == search.Status);

        if (!string.IsNullOrEmpty(search.SearchTerm))
        {
            query = query.Where(d => d.Title.Contains(search.SearchTerm) ||
                                    d.Description!.Contains(search.SearchTerm) ||
                                    d.DocumentNumber!.Contains(search.SearchTerm));
        }

        if (search.IsExpired == true)
            query = query.Where(d => d.ExpiryDate.HasValue && d.ExpiryDate.Value.Date < DateTime.Today);

        if (search.IsExpiringSoon == true)
            query = query.Where(d => d.ExpiryDate.HasValue &&
                                    d.ExpiryDate.Value.Date > DateTime.Today &&
                                    d.ExpiryDate.Value.Date <= DateTime.Today.AddDays(30));

        if (search.RequiresApproval == true)
            query = query.Where(d => d.RequiresApproval && d.ApprovalStatus == "Pending");

        if (search.IsConfidential.HasValue)
            query = query.Where(d => d.IsConfidential == search.IsConfidential.Value);

        if (search.ExpiryDateFrom.HasValue)
            query = query.Where(d => d.ExpiryDate >= search.ExpiryDateFrom.Value);

        if (search.ExpiryDateTo.HasValue)
            query = query.Where(d => d.ExpiryDate <= search.ExpiryDateTo.Value);

        if (search.UploadedFrom.HasValue)
            query = query.Where(d => d.UploadedAt >= search.UploadedFrom.Value);

        if (search.UploadedTo.HasValue)
            query = query.Where(d => d.UploadedAt <= search.UploadedTo.Value);

        if (!string.IsNullOrEmpty(search.Tags))
            query = query.Where(d => d.Tags != null && d.Tags.Contains(search.Tags));

        // NEW: Document linking filters
        if (search.UploadedByUserId.HasValue)
            query = query.Where(d => d.UploadedByUserId == search.UploadedByUserId.Value);

        if (search.AssignedToUserId.HasValue)
            query = query.Where(d => d.AssignedToUserId == search.AssignedToUserId.Value);

        if (search.CertificationId.HasValue)
            query = query.Where(d => d.CertificationId == search.CertificationId.Value);

        if (search.PPEAssignmentId.HasValue)
            query = query.Where(d => d.PPEAssignmentId == search.PPEAssignmentId.Value);

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)search.PageSize);

        var documents = await query
            .OrderByDescending(d => d.UploadedAt)
            .Skip((search.PageNumber - 1) * search.PageSize)
            .Take(search.PageSize)
            .ToListAsync();

        return new DocumentSearchResultDto
        {
            Documents = documents.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            PageNumber = search.PageNumber,
            PageSize = search.PageSize,
            TotalPages = totalPages
        };
    }

    /// <summary>
    /// Get documents visible to a specific user
    /// A user can see documents that:
    /// - Belong to them (UserId)
    /// - Were uploaded by them (UploadedByUserId)
    /// - Were assigned to them (AssignedToUserId)
    /// </summary>
    public async Task<DocumentSearchResultDto> GetMyDocumentsAsync(int currentUserId, DocumentSearchDto search)
    {
        var query = _context.EmployeeDocuments
            .Include(d => d.User)
            .Include(d => d.Category)
            .Include(d => d.UploadedBy)
            .Where(d =>
                d.UserId == currentUserId ||              // Documents I own
                d.UploadedByUserId == currentUserId ||    // Documents I uploaded
                d.AssignedToUserId == currentUserId)      // Documents assigned to me
            .AsQueryable();

        // Apply additional filters
        if (search.CategoryId.HasValue)
            query = query.Where(d => d.DocumentCategoryId == search.CategoryId.Value);

        if (!string.IsNullOrEmpty(search.Status))
            query = query.Where(d => d.Status == search.Status);

        if (!string.IsNullOrEmpty(search.SearchTerm))
        {
            query = query.Where(d => d.Title.Contains(search.SearchTerm) ||
                                    d.Description!.Contains(search.SearchTerm) ||
                                    d.DocumentNumber!.Contains(search.SearchTerm));
        }

        if (search.IsExpired == true)
            query = query.Where(d => d.ExpiryDate.HasValue && d.ExpiryDate.Value.Date < DateTime.Today);

        if (search.IsExpiringSoon == true)
            query = query.Where(d => d.ExpiryDate.HasValue &&
                                    d.ExpiryDate.Value.Date > DateTime.Today &&
                                    d.ExpiryDate.Value.Date <= DateTime.Today.AddDays(30));

        if (search.IsConfidential.HasValue)
            query = query.Where(d => d.IsConfidential == search.IsConfidential.Value);

        if (search.ExpiryDateFrom.HasValue)
            query = query.Where(d => d.ExpiryDate >= search.ExpiryDateFrom.Value);

        if (search.ExpiryDateTo.HasValue)
            query = query.Where(d => d.ExpiryDate <= search.ExpiryDateTo.Value);

        if (search.UploadedFrom.HasValue)
            query = query.Where(d => d.UploadedAt >= search.UploadedFrom.Value);

        if (search.UploadedTo.HasValue)
            query = query.Where(d => d.UploadedAt <= search.UploadedTo.Value);

        if (!string.IsNullOrEmpty(search.Tags))
            query = query.Where(d => d.Tags != null && d.Tags.Contains(search.Tags));

        if (search.CertificationId.HasValue)
            query = query.Where(d => d.CertificationId == search.CertificationId.Value);

        if (search.PPEAssignmentId.HasValue)
            query = query.Where(d => d.PPEAssignmentId == search.PPEAssignmentId.Value);

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)search.PageSize);

        var documents = await query
            .OrderByDescending(d => d.UploadedAt)
            .Skip((search.PageNumber - 1) * search.PageSize)
            .Take(search.PageSize)
            .ToListAsync();

        return new DocumentSearchResultDto
        {
            Documents = documents.Select(MapToDto).ToList(),
            TotalCount = totalCount,
            PageNumber = search.PageNumber,
            PageSize = search.PageSize,
            TotalPages = totalPages
        };
    }

    public async Task<EmployeeDocumentDto?> GetDocumentByIdAsync(int id)
    {
        var document = await _context.EmployeeDocuments
            .Include(d => d.User)
            .Include(d => d.Category)
            .Include(d => d.UploadedBy)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null) return null;

        // Update last accessed timestamp
        document.LastAccessedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return MapToDto(document);
    }

    public async Task<EmployeeDocumentDto> CreateDocumentAsync(
        CreateEmployeeDocumentDto dto,
        Stream fileStream,
        string fileName,
        string contentType,
        int uploadedByUserId)
    {
        var category = await _context.DocumentCategories.FindAsync(dto.DocumentCategoryId);
        if (category == null)
            throw new ArgumentException("Invalid category");

        // Validate file extension
        var fileExtension = Path.GetExtension(fileName).ToLower();
        if (!string.IsNullOrEmpty(category.AllowedExtensions))
        {
            var allowedExtensions = category.AllowedExtensions.Split(',')
                .Select(e => e.Trim().ToLower()).ToList();
            if (!allowedExtensions.Contains(fileExtension))
                throw new ArgumentException($"File type {fileExtension} not allowed for this category");
        }

        // Validate file size
        var fileSize = fileStream.Length;
        if (category.MaxFileSizeBytes.HasValue && fileSize > category.MaxFileSizeBytes.Value)
            throw new ArgumentException($"File size exceeds maximum allowed size");

        // Generate unique file path
        var userFolder = Path.Combine(_storagePath, dto.UserId.ToString());
        Directory.CreateDirectory(userFolder);

        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        var filePath = Path.Combine(userFolder, uniqueFileName);

        // Save file
        using (var fileStreamOut = File.Create(filePath))
        {
            await fileStream.CopyToAsync(fileStreamOut);
        }

        // Create document record
        var document = new EmployeeDocument
        {
            UserId = dto.UserId,
            DocumentCategoryId = dto.DocumentCategoryId,
            Title = dto.Title,
            Description = dto.Description,
            FileName = fileName,
            FileExtension = fileExtension,
            FileSizeBytes = fileSize,
            FilePath = filePath,
            ContentType = contentType,
            IssueDate = dto.IssueDate,
            ExpiryDate = dto.ExpiryDate,
            IssuingAuthority = dto.IssuingAuthority,
            DocumentNumber = dto.DocumentNumber,
            Status = "Active",
            IsConfidential = dto.IsConfidential || category.IsConfidentialByDefault,
            RequiresReview = dto.RequiresReview,
            NextReviewDate = dto.NextReviewDate,
            IsPersonalData = dto.IsPersonalData || category.IsPersonalDataCategory,
            RequiresConsent = dto.RequiresConsent,
            ConsentGrantedDate = dto.ConsentGrantedDate,
            DataRetentionUntil = dto.DataRetentionUntil ??
                (category.DefaultRetentionYears.HasValue
                    ? DateTime.UtcNow.AddYears(category.DefaultRetentionYears.Value)
                    : null),
            DataProcessingPurpose = dto.DataProcessingPurpose,
            Version = 1,
            UploadedByUserId = uploadedByUserId,
            UploadedAt = DateTime.UtcNow,
            RequiresApproval = category.RequiresApproval,
            ApprovalStatus = category.RequiresApproval ? "Pending" : null,
            Notes = dto.Notes,
            Tags = dto.Tags
        };

        _context.EmployeeDocuments.Add(document);
        await _context.SaveChangesAsync();

        return (await GetDocumentByIdAsync(document.Id))!;
    }

    public async Task<EmployeeDocumentDto?> UpdateDocumentAsync(int id, UpdateEmployeeDocumentDto dto, int modifiedByUserId)
    {
        var document = await _context.EmployeeDocuments.FindAsync(id);
        if (document == null) return null;

        document.Title = dto.Title;
        document.Description = dto.Description;
        document.DocumentCategoryId = dto.DocumentCategoryId;
        document.IssueDate = dto.IssueDate;
        document.ExpiryDate = dto.ExpiryDate;
        document.IssuingAuthority = dto.IssuingAuthority;
        document.DocumentNumber = dto.DocumentNumber;
        document.Status = dto.Status;
        document.IsConfidential = dto.IsConfidential;
        document.RequiresReview = dto.RequiresReview;
        document.NextReviewDate = dto.NextReviewDate;
        document.Notes = dto.Notes;
        document.Tags = dto.Tags;
        document.LastModifiedByUserId = modifiedByUserId;
        document.LastModifiedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return await GetDocumentByIdAsync(id);
    }

    public async Task<bool> DeleteDocumentAsync(int id)
    {
        var document = await _context.EmployeeDocuments.FindAsync(id);
        if (document == null) return false;

        // Delete physical file
        if (File.Exists(document.FilePath))
        {
            File.Delete(document.FilePath);
        }

        _context.EmployeeDocuments.Remove(document);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<byte[]> DownloadDocumentAsync(int id)
    {
        var document = await _context.EmployeeDocuments.FindAsync(id);
        if (document == null)
            throw new FileNotFoundException("Document not found");

        if (!File.Exists(document.FilePath))
            throw new FileNotFoundException("Physical file not found");

        // Update last accessed timestamp
        document.LastAccessedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return await File.ReadAllBytesAsync(document.FilePath);
    }

    // ============ Approval Workflow ============

    public async Task<EmployeeDocumentDto?> ApproveDocumentAsync(int id, int approvedByUserId, string? notes)
    {
        var document = await _context.EmployeeDocuments.FindAsync(id);
        if (document == null || !document.RequiresApproval) return null;

        document.ApprovalStatus = "Approved";
        document.ApprovedByUserId = approvedByUserId;
        document.ApprovedAt = DateTime.UtcNow;
        document.ApprovalNotes = notes;

        await _context.SaveChangesAsync();
        return await GetDocumentByIdAsync(id);
    }

    public async Task<EmployeeDocumentDto?> RejectDocumentAsync(int id, int rejectedByUserId, string reason)
    {
        var document = await _context.EmployeeDocuments.FindAsync(id);
        if (document == null || !document.RequiresApproval) return null;

        document.ApprovalStatus = "Rejected";
        document.ApprovedByUserId = rejectedByUserId;
        document.ApprovedAt = DateTime.UtcNow;
        document.ApprovalNotes = reason;
        document.Status = "Rejected";

        await _context.SaveChangesAsync();
        return await GetDocumentByIdAsync(id);
    }

    // ============ Dashboard ============

    public async Task<DocumentDashboardDto> GetDashboardAsync(int? departmentId = null)
    {
        var query = _context.EmployeeDocuments
            .Include(d => d.User)
            .Include(d => d.Category)
            .AsQueryable();

        if (departmentId.HasValue)
            query = query.Where(d => d.User.DepartmentId == departmentId.Value);

        var documents = await query.ToListAsync();

        var dashboard = new DocumentDashboardDto
        {
            TotalDocuments = documents.Count,
            ActiveDocuments = documents.Count(d => d.Status == "Active"),
            ExpiredDocuments = documents.Count(d => d.IsExpired),
            ExpiringSoonCount = documents.Count(d => d.IsExpiringSoon),
            PendingApprovalCount = documents.Count(d => d.RequiresApproval && d.ApprovalStatus == "Pending"),
            RequiresReviewCount = documents.Count(d => d.RequiresReview &&
                d.NextReviewDate.HasValue && d.NextReviewDate.Value <= DateTime.Today),
            ConfidentialDocuments = documents.Count(d => d.IsConfidential),
            TotalStorageBytes = documents.Sum(d => d.FileSizeBytes),
            TotalStorageFormatted = FormatFileSize(documents.Sum(d => d.FileSizeBytes))
        };

        // Category stats
        dashboard.CategoryStats = documents
            .GroupBy(d => d.Category)
            .Select(g => new DocumentCategoryStatsDto
            {
                CategoryId = g.Key.Id,
                CategoryName = g.Key.Name,
                CategoryIcon = g.Key.Icon,
                CategoryColor = g.Key.Color,
                DocumentCount = g.Count(),
                ExpiredCount = g.Count(d => d.IsExpired),
                TotalSizeBytes = g.Sum(d => d.FileSizeBytes)
            })
            .OrderByDescending(s => s.DocumentCount)
            .ToList();

        // Expiring documents
        dashboard.ExpiringDocuments = documents
            .Where(d => d.IsExpiringSoon)
            .OrderBy(d => d.ExpiryDate)
            .Take(10)
            .Select(MapToDto)
            .ToList();

        // Pending approvals
        dashboard.PendingApprovals = documents
            .Where(d => d.RequiresApproval && d.ApprovalStatus == "Pending")
            .OrderByDescending(d => d.UploadedAt)
            .Take(10)
            .Select(MapToDto)
            .ToList();

        // Recent uploads
        dashboard.RecentUploads = documents
            .OrderByDescending(d => d.UploadedAt)
            .Take(10)
            .Select(MapToDto)
            .ToList();

        return dashboard;
    }

    // ============ GDPR Compliance ============

    public async Task<GdprComplianceDto> GetGdprComplianceAsync()
    {
        var personalDataDocs = await _context.EmployeeDocuments
            .Where(d => d.IsPersonalData)
            .ToListAsync();

        var nearingRetention = personalDataDocs
            .Where(d => d.DataRetentionUntil.HasValue &&
                       d.DataRetentionUntil.Value <= DateTime.Today.AddMonths(3))
            .ToList();

        var pastRetention = personalDataDocs
            .Where(d => d.DataRetentionUntil.HasValue &&
                       d.DataRetentionUntil.Value < DateTime.Today)
            .ToList();

        return new GdprComplianceDto
        {
            TotalPersonalDataDocuments = personalDataDocs.Count,
            DocumentsWithConsent = personalDataDocs.Count(d => d.RequiresConsent && d.ConsentGrantedDate.HasValue),
            DocumentsWithoutConsent = personalDataDocs.Count(d => d.RequiresConsent && !d.ConsentGrantedDate.HasValue),
            DocumentsNearingRetention = nearingRetention.Count,
            DocumentsPastRetention = pastRetention.Count,
            RetentionAlerts = pastRetention.Select(d => new DocumentRetentionAlertDto
            {
                DocumentId = d.Id,
                DocumentTitle = d.Title,
                UserId = d.UserId,
                EmployeeName = $"{d.User.FirstName} {d.User.LastName}",
                DataRetentionUntil = d.DataRetentionUntil,
                DaysUntilDeletion = (int)(d.DataRetentionUntil!.Value - DateTime.Today).TotalDays,
                AlertLevel = d.DataRetentionUntil.Value < DateTime.Today ? "Critical" : "Warning"
            }).ToList()
        };
    }

    public async Task<int> ProcessDataDeletionAsync(int userId)
    {
        var documents = await _context.EmployeeDocuments
            .Where(d => d.UserId == userId)
            .ToListAsync();

        foreach (var document in documents)
        {
            if (File.Exists(document.FilePath))
            {
                File.Delete(document.FilePath);
            }
        }

        _context.EmployeeDocuments.RemoveRange(documents);
        await _context.SaveChangesAsync();

        return documents.Count;
    }

    // ============ Utilities ============

    private EmployeeDocumentDto MapToDto(EmployeeDocument document)
    {
        return new EmployeeDocumentDto
        {
            Id = document.Id,
            UserId = document.UserId,
            EmployeeName = $"{document.User.FirstName} {document.User.LastName}",
            DocumentCategoryId = document.DocumentCategoryId,
            CategoryName = document.Category.Name,
            CategoryIcon = document.Category.Icon,
            CategoryColor = document.Category.Color,
            Title = document.Title,
            Description = document.Description,
            FileName = document.FileName,
            FileExtension = document.FileExtension,
            FileSizeBytes = document.FileSizeBytes,
            FileSizeFormatted = FormatFileSize(document.FileSizeBytes),
            ContentType = document.ContentType,
            IssueDate = document.IssueDate,
            ExpiryDate = document.ExpiryDate,
            IssuingAuthority = document.IssuingAuthority,
            DocumentNumber = document.DocumentNumber,
            Status = document.Status,
            IsConfidential = document.IsConfidential,
            RequiresReview = document.RequiresReview,
            NextReviewDate = document.NextReviewDate,
            IsPersonalData = document.IsPersonalData,
            RequiresConsent = document.RequiresConsent,
            ConsentGrantedDate = document.ConsentGrantedDate,
            DataRetentionUntil = document.DataRetentionUntil,
            DataProcessingPurpose = document.DataProcessingPurpose,
            Version = document.Version,
            PreviousVersionId = document.PreviousVersionId,
            UploadedByUserId = document.UploadedByUserId,
            UploadedByName = document.UploadedBy != null ? $"{document.UploadedBy.FirstName} {document.UploadedBy.LastName}" : "Unknown",
            UploadedAt = document.UploadedAt,
            LastAccessedAt = document.LastAccessedAt,
            LastModifiedAt = document.LastModifiedAt,
            RequiresApproval = document.RequiresApproval,
            ApprovalStatus = document.ApprovalStatus,
            ApprovedByUserId = document.ApprovedByUserId,
            ApprovedAt = document.ApprovedAt,
            ApprovalNotes = document.ApprovalNotes,
            Notes = document.Notes,
            Tags = document.Tags,
            IsExpired = document.IsExpired,
            IsExpiringSoon = document.IsExpiringSoon
        };
    }

    private string FormatFileSize(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;

        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }

        return $"{len:0.##} {sizes[order]}";
    }
}
