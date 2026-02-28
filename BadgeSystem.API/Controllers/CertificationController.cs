using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/certification")]
public class CertificationController : BaseApiController
{
    private readonly CertificationService _certificationService;

    public CertificationController(CertificationService certificationService)
    {
        _certificationService = certificationService;
    }

    // Dashboard

    [HttpGet("dashboard")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<CertificationDashboardDto>> GetDashboard([FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();

        // Manager can only see their department
        if (IsManager)
        {
            EnsureCanAccessDepartment(departmentId);
            departmentId = CurrentUserDepartmentId;
        }

        return await ExecuteAsync(() => _certificationService.GetDashboardAsync(departmentId));
    }

    // Certification Types

    [HttpGet("types")]
    public async Task<ActionResult<List<CertificationTypeDto>>> GetAllTypes([FromQuery] bool includeInactive = false)
    {
        return await ExecuteAsync(() => _certificationService.GetAllCertificationTypesAsync(includeInactive));
    }

    [HttpGet("types/{id}")]
    public async Task<ActionResult<CertificationTypeDto>> GetTypeById(int id)
    {
        var type = await _certificationService.GetCertificationTypeByIdAsync(id);
        if (type == null)
            return NotFound(new { message = "Certification type not found" });
        return Ok(type);
    }

    [HttpPost("types")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CertificationTypeDto>> CreateType([FromBody] CreateCertificationTypeDto dto)
    {
        EnsureIsAdmin();
        var type = await _certificationService.CreateCertificationTypeAsync(dto);
        return CreatedAtAction(nameof(GetTypeById), new { id = type.Id }, type);
    }

    [HttpPut("types/{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CertificationTypeDto>> UpdateType(int id, [FromBody] UpdateCertificationTypeDto dto)
    {
        EnsureIsAdmin();
        var type = await _certificationService.UpdateCertificationTypeAsync(id, dto);
        if (type == null)
            return NotFound(new { message = "Certification type not found" });
        return Ok(type);
    }

    // Employee Certifications

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<EmployeeCertificationDto>>> GetCertificationsByUser(int userId, [FromQuery] bool includeExpired = false)
    {
        EnsureCanAccessUser(userId);
        return await ExecuteAsync(() => _certificationService.GetCertificationsByUserAsync(userId, includeExpired));
    }

    [HttpGet("expiring")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<List<EmployeeCertificationDto>>> GetExpiringCertifications([FromQuery] int daysThreshold = 30, [FromQuery] int? departmentId = null)
    {
        EnsureIsAdminOrManager();

        // Manager can only see their department
        if (IsManager)
        {
            EnsureCanAccessDepartment(departmentId);
            departmentId = CurrentUserDepartmentId;
        }

        return await ExecuteAsync(() => _certificationService.GetExpiringCertificationsAsync(daysThreshold, departmentId));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeCertificationDto>> GetCertificationById(int id)
    {
        var certification = await _certificationService.GetCertificationByIdAsync(id);
        if (certification == null)
            return NotFound(new { message = "Certification not found" });

        // Employees can only see their own certifications
        EnsureCanAccessUser(certification.UserId);

        return Ok(certification);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<EmployeeCertificationDto>> CreateCertification([FromBody] CreateEmployeeCertificationDto dto)
    {
        EnsureIsAdminOrManager();
        var certification = await _certificationService.CreateCertificationAsync(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetCertificationById), new { id = certification.Id }, certification);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult<EmployeeCertificationDto>> UpdateCertification(int id, [FromBody] UpdateEmployeeCertificationDto dto)
    {
        EnsureIsAdminOrManager();
        var certification = await _certificationService.UpdateCertificationAsync(id, dto);
        if (certification == null)
            return NotFound(new { message = "Certification not found" });
        return Ok(certification);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteCertification(int id)
    {
        EnsureIsAdmin();
        var result = await _certificationService.DeleteCertificationAsync(id);
        if (!result)
            return NotFound(new { message = "Certification not found" });
        return NoContent();
    }

    // Document Upload/Download

    [HttpPost("{id}/document")]
    [RequestSizeLimit(10_000_000)] // 10MB limit
    [Authorize(Roles = "Admin,Manager")]
    public async Task<ActionResult> UploadDocument(int id, IFormFile file)
    {
        EnsureIsAdminOrManager();
        return await ExecuteAsync(async () =>
        {
            await _certificationService.UploadDocumentAsync(id, file);
        });
    }

    [HttpGet("{id}/document")]
    public async Task<IActionResult> DownloadDocument(int id)
    {
        var result = await _certificationService.DownloadDocumentAsync(id);
        if (result == null)
            return NotFound(new { message = "Document not found" });

        return File(result.Value.content, result.Value.contentType, result.Value.fileName);
    }
}
