using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class CertificationService
{
    private readonly ApplicationDbContext _context;
    private readonly string _uploadPath;

    public CertificationService(ApplicationDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _uploadPath = Path.Combine(env.ContentRootPath, "uploads", "certifications");

        // Ensure upload directory exists
        if (!Directory.Exists(_uploadPath))
            Directory.CreateDirectory(_uploadPath);
    }

    // Certification Types

    public async Task<List<CertificationTypeDto>> GetAllCertificationTypesAsync(bool includeInactive = false)
    {
        var query = _context.CertificationTypes
            .Include(t => t.EmployeeCertifications)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(t => t.IsActive);

        var types = await query.ToListAsync();

        return types.Select(t => new CertificationTypeDto
        {
            Id = t.Id,
            Name = t.Name,
            Description = t.Description,
            Category = t.Category,
            RequiresRenewal = t.RequiresRenewal,
            ValidityMonths = t.ValidityMonths,
            AlertDaysBeforeExpiry = t.AlertDaysBeforeExpiry,
            IsMandatory = t.IsMandatory,
            IssuingAuthority = t.IssuingAuthority,
            RequiresDocument = t.RequiresDocument,
            IsActive = t.IsActive,
            TotalCertificationsCount = t.EmployeeCertifications.Count,
            ValidCertificationsCount = t.EmployeeCertifications.Count(c => c.Status == "Valid"),
            ExpiredCertificationsCount = t.EmployeeCertifications.Count(c => c.Status == "Expired")
        }).ToList();
    }

    public async Task<CertificationTypeDto?> GetCertificationTypeByIdAsync(int id)
    {
        var type = await _context.CertificationTypes
            .Include(t => t.EmployeeCertifications)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (type == null) return null;

        return new CertificationTypeDto
        {
            Id = type.Id,
            Name = type.Name,
            Description = type.Description,
            Category = type.Category,
            RequiresRenewal = type.RequiresRenewal,
            ValidityMonths = type.ValidityMonths,
            AlertDaysBeforeExpiry = type.AlertDaysBeforeExpiry,
            IsMandatory = type.IsMandatory,
            IssuingAuthority = type.IssuingAuthority,
            RequiresDocument = type.RequiresDocument,
            IsActive = type.IsActive,
            TotalCertificationsCount = type.EmployeeCertifications.Count,
            ValidCertificationsCount = type.EmployeeCertifications.Count(c => c.Status == "Valid"),
            ExpiredCertificationsCount = type.EmployeeCertifications.Count(c => c.Status == "Expired")
        };
    }

    public async Task<CertificationTypeDto> CreateCertificationTypeAsync(CreateCertificationTypeDto dto)
    {
        var type = new CertificationType
        {
            Name = dto.Name,
            Description = dto.Description,
            Category = dto.Category,
            RequiresRenewal = dto.RequiresRenewal,
            ValidityMonths = dto.ValidityMonths,
            AlertDaysBeforeExpiry = dto.AlertDaysBeforeExpiry,
            IsMandatory = dto.IsMandatory,
            IssuingAuthority = dto.IssuingAuthority,
            RequiresDocument = dto.RequiresDocument,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.CertificationTypes.Add(type);
        await _context.SaveChangesAsync();

        return (await GetCertificationTypeByIdAsync(type.Id))!;
    }

    public async Task<CertificationTypeDto?> UpdateCertificationTypeAsync(int id, UpdateCertificationTypeDto dto)
    {
        var type = await _context.CertificationTypes.FindAsync(id);
        if (type == null) return null;

        type.Name = dto.Name;
        type.Description = dto.Description;
        type.Category = dto.Category;
        type.RequiresRenewal = dto.RequiresRenewal;
        type.ValidityMonths = dto.ValidityMonths;
        type.AlertDaysBeforeExpiry = dto.AlertDaysBeforeExpiry;
        type.IsMandatory = dto.IsMandatory;
        type.IssuingAuthority = dto.IssuingAuthority;
        type.RequiresDocument = dto.RequiresDocument;
        type.IsActive = dto.IsActive;
        type.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetCertificationTypeByIdAsync(id);
    }

    // Employee Certifications

    public async Task<List<EmployeeCertificationDto>> GetCertificationsByUserAsync(int userId, bool includeExpired = false)
    {
        var query = _context.EmployeeCertifications
            .Include(c => c.CertificationType)
            .Include(c => c.User)
                .ThenInclude(u => u.Department)
            .Include(c => c.CreatedBy)
            .Where(c => c.UserId == userId);

        if (!includeExpired)
            query = query.Where(c => c.Status != "Expired" && c.Status != "Revoked");

        var certifications = await query.OrderByDescending(c => c.IssueDate).ToListAsync();

        return certifications.Select(MapCertificationToDto).ToList();
    }

    public async Task<List<EmployeeCertificationDto>> GetExpiringCertificationsAsync(int daysThreshold = 30, int? departmentId = null)
    {
        var today = DateTime.UtcNow.Date;
        var thresholdDate = today.AddDays(daysThreshold);

        var query = _context.EmployeeCertifications
            .Include(c => c.CertificationType)
            .Include(c => c.User)
                .ThenInclude(u => u.Department)
            .Where(c => c.Status == "Valid" && c.ExpiryDate.HasValue && c.ExpiryDate <= thresholdDate && c.ExpiryDate >= today);

        if (departmentId.HasValue)
            query = query.Where(c => c.User.DepartmentId == departmentId.Value);

        var certifications = await query.OrderBy(c => c.ExpiryDate).ToListAsync();

        return certifications.Select(MapCertificationToDto).ToList();
    }

    public async Task<EmployeeCertificationDto?> GetCertificationByIdAsync(int id)
    {
        var certification = await _context.EmployeeCertifications
            .Include(c => c.CertificationType)
            .Include(c => c.User)
                .ThenInclude(u => u.Department)
            .Include(c => c.CreatedBy)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (certification == null) return null;

        return MapCertificationToDto(certification);
    }

    public async Task<EmployeeCertificationDto> CreateCertificationAsync(CreateEmployeeCertificationDto dto, int createdById)
    {
        var certification = new EmployeeCertification
        {
            UserId = dto.UserId,
            CertificationTypeId = dto.CertificationTypeId,
            CertificateNumber = dto.CertificateNumber,
            IssueDate = dto.IssueDate,
            ExpiryDate = dto.ExpiryDate,
            Status = "Valid",
            IssuedBy = dto.IssuedBy,
            Grade = dto.Grade,
            Notes = dto.Notes,
            SendRenewalReminder = dto.SendRenewalReminder,
            RenewedFromId = dto.RenewedFromId,
            CreatedById = createdById,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Update status of renewed certificate
        if (dto.RenewedFromId.HasValue)
        {
            var oldCert = await _context.EmployeeCertifications.FindAsync(dto.RenewedFromId.Value);
            if (oldCert != null)
            {
                oldCert.Status = "Renewed";
                oldCert.UpdatedAt = DateTime.UtcNow;
            }
        }

        _context.EmployeeCertifications.Add(certification);
        await _context.SaveChangesAsync();

        return (await GetCertificationByIdAsync(certification.Id))!;
    }

    public async Task<EmployeeCertificationDto?> UpdateCertificationAsync(int id, UpdateEmployeeCertificationDto dto)
    {
        var certification = await _context.EmployeeCertifications.FindAsync(id);
        if (certification == null) return null;

        certification.CertificateNumber = dto.CertificateNumber;
        certification.IssueDate = dto.IssueDate;
        certification.ExpiryDate = dto.ExpiryDate;
        certification.Status = dto.Status;
        certification.IssuedBy = dto.IssuedBy;
        certification.Grade = dto.Grade;
        certification.Notes = dto.Notes;
        certification.SendRenewalReminder = dto.SendRenewalReminder;
        certification.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetCertificationByIdAsync(id);
    }

    public async Task<bool> DeleteCertificationAsync(int id)
    {
        var certification = await _context.EmployeeCertifications.FindAsync(id);
        if (certification == null) return false;

        // Delete associated document if exists
        if (!string.IsNullOrEmpty(certification.DocumentPath) && File.Exists(certification.DocumentPath))
        {
            try
            {
                File.Delete(certification.DocumentPath);
            }
            catch { /* Ignore file deletion errors */ }
        }

        _context.EmployeeCertifications.Remove(certification);
        await _context.SaveChangesAsync();

        return true;
    }

    // Document Upload

    public async Task<DocumentUploadResponseDto> UploadDocumentAsync(int certificationId, IFormFile file)
    {
        var certification = await _context.EmployeeCertifications.FindAsync(certificationId);
        if (certification == null)
            throw new Exception("Certification not found");

        // Validate file
        var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
            throw new Exception("Invalid file type. Allowed: PDF, JPG, PNG");

        // Delete old document if exists
        if (!string.IsNullOrEmpty(certification.DocumentPath) && File.Exists(certification.DocumentPath))
        {
            File.Delete(certification.DocumentPath);
        }

        // Generate unique filename
        var fileName = $"{certificationId}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(_uploadPath, fileName);

        // Save file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Update certification record
        certification.DocumentPath = filePath;
        certification.DocumentFileName = file.FileName;
        certification.DocumentMimeType = file.ContentType;
        certification.DocumentSize = file.Length;
        certification.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new DocumentUploadResponseDto
        {
            FileName = file.FileName,
            FilePath = filePath,
            FileSize = file.Length,
            MimeType = file.ContentType
        };
    }

    public async Task<(byte[] content, string contentType, string fileName)?> DownloadDocumentAsync(int certificationId)
    {
        var certification = await _context.EmployeeCertifications.FindAsync(certificationId);
        if (certification == null || string.IsNullOrEmpty(certification.DocumentPath))
            return null;

        if (!File.Exists(certification.DocumentPath))
            return null;

        var content = await File.ReadAllBytesAsync(certification.DocumentPath);
        return (content, certification.DocumentMimeType ?? "application/octet-stream", certification.DocumentFileName ?? "document");
    }

    // Dashboard

    public async Task<CertificationDashboardDto> GetDashboardAsync(int? departmentId = null)
    {
        var totalTypes = await _context.CertificationTypes.CountAsync(t => t.IsActive);

        var certificationsQuery = _context.EmployeeCertifications
            .Include(c => c.User)
                .ThenInclude(u => u.Department)
            .AsQueryable();

        if (departmentId.HasValue)
            certificationsQuery = certificationsQuery.Where(c => c.User.DepartmentId == departmentId.Value);

        var totalCertifications = await certificationsQuery.CountAsync();
        var validCertifications = await certificationsQuery.CountAsync(c => c.Status == "Valid");
        var expiredCertifications = await certificationsQuery.CountAsync(c => c.Status == "Expired");

        var today = DateTime.UtcNow.Date;
        var thresholdDate = today.AddDays(30);

        var expiringCertifications = await certificationsQuery
            .CountAsync(c => c.Status == "Valid" && c.ExpiryDate.HasValue && c.ExpiryDate <= thresholdDate && c.ExpiryDate >= today);

        var pendingRenewals = await certificationsQuery
            .CountAsync(c => c.Status == "PendingRenewal");

        var expiringList = await GetExpiringCertificationsAsync(30, departmentId);
        var expiredList = await certificationsQuery
            .Include(c => c.CertificationType)
            .Where(c => c.Status == "Expired")
            .OrderByDescending(c => c.ExpiryDate)
            .Take(10)
            .ToListAsync();

        // Compliance by department
        var complianceData = await _context.Users
            .Include(u => u.Department)
            .Where(u => u.IsActive && u.Role == "Employee")
            .GroupBy(u => new { u.DepartmentId, DepartmentName = u.Department != null ? u.Department.Name : "No Department" })
            .Select(g => new
            {
                g.Key.DepartmentId,
                g.Key.DepartmentName,
                TotalEmployees = g.Count()
            })
            .ToListAsync();

        var compliance = new List<CertificationComplianceDto>();
        foreach (var dept in complianceData)
        {
            var empWithExpired = await _context.EmployeeCertifications
                .Where(c => c.User.DepartmentId == dept.DepartmentId && c.Status == "Expired")
                .Select(c => c.UserId)
                .Distinct()
                .CountAsync();

            var empWithExpiringSoon = await _context.EmployeeCertifications
                .Where(c => c.User.DepartmentId == dept.DepartmentId &&
                       c.Status == "Valid" &&
                       c.ExpiryDate.HasValue &&
                       c.ExpiryDate <= thresholdDate &&
                       c.ExpiryDate >= today)
                .Select(c => c.UserId)
                .Distinct()
                .CountAsync();

            var compliancePercentage = dept.TotalEmployees > 0
                ? ((dept.TotalEmployees - empWithExpired) / (decimal)dept.TotalEmployees) * 100
                : 100;

            compliance.Add(new CertificationComplianceDto
            {
                DepartmentId = dept.DepartmentId,
                DepartmentName = dept.DepartmentName,
                TotalEmployees = dept.TotalEmployees,
                EmployeesWithExpiredCerts = empWithExpired,
                EmployeesWithExpiringSoon = empWithExpiringSoon,
                CompliancePercentage = Math.Round(compliancePercentage, 1)
            });
        }

        return new CertificationDashboardDto
        {
            TotalTypes = totalTypes,
            TotalCertifications = totalCertifications,
            ValidCertifications = validCertifications,
            ExpiredCertifications = expiredCertifications,
            ExpiringCertifications = expiringCertifications,
            PendingRenewals = pendingRenewals,
            ExpiringCertificationsList = expiringList,
            ExpiredCertificationsList = expiredList.Select(MapCertificationToDto).ToList(),
            ComplianceByDepartment = compliance
        };
    }

    // Helper Methods

    private EmployeeCertificationDto MapCertificationToDto(EmployeeCertification certification)
    {
        var daysUntilExpiry = certification.ExpiryDate.HasValue
            ? (int?)(certification.ExpiryDate.Value.Date - DateTime.UtcNow.Date).TotalDays
            : null;

        var alertThreshold = certification.CertificationType.AlertDaysBeforeExpiry;

        return new EmployeeCertificationDto
        {
            Id = certification.Id,
            UserId = certification.UserId,
            UserFullName = certification.User.FullName,
            DepartmentName = certification.User.Department?.Name,
            CertificationTypeId = certification.CertificationTypeId,
            CertificationTypeName = certification.CertificationType.Name,
            CertificationCategory = certification.CertificationType.Category,
            CertificateNumber = certification.CertificateNumber,
            IssueDate = certification.IssueDate,
            ExpiryDate = certification.ExpiryDate,
            Status = certification.Status,
            IssuedBy = certification.IssuedBy,
            HasDocument = !string.IsNullOrEmpty(certification.DocumentPath),
            DocumentFileName = certification.DocumentFileName,
            Grade = certification.Grade,
            Notes = certification.Notes,
            SendRenewalReminder = certification.SendRenewalReminder,
            DaysUntilExpiry = daysUntilExpiry,
            IsExpiringSoon = daysUntilExpiry.HasValue && daysUntilExpiry <= alertThreshold && daysUntilExpiry > 0,
            IsExpired = daysUntilExpiry.HasValue && daysUntilExpiry < 0,
            RenewedFromId = certification.RenewedFromId,
            CreatedByName = certification.CreatedBy?.FullName,
            CreatedAt = certification.CreatedAt
        };
    }
}
