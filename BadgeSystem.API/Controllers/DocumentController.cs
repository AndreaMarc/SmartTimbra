using BadgeSystem.API.Controllers.Base;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BadgeSystem.API.Controllers;

[Route("api/document")]
[Authorize(Roles = "Admin,Manager")]
public class DocumentController : BaseApiController
{
    private readonly DocumentService _documentService;
    private readonly ILogger<DocumentController> _logger;

    public DocumentController(DocumentService documentService, ILogger<DocumentController> logger)
    {
        _documentService = documentService;
        _logger = logger;
    }

    // ============ Document Categories ============

    [HttpGet("categories")]
    public async Task<ActionResult<List<DocumentCategoryDto>>> GetCategories([FromQuery] bool includeInactive = false)
    {
        return await ExecuteAsync(() => _documentService.GetAllCategoriesAsync(includeInactive));
    }

    [HttpGet("categories/{id}")]
    public async Task<ActionResult<DocumentCategoryDto>> GetCategoryById(int id)
    {
        var category = await _documentService.GetCategoryByIdAsync(id);
        if (category == null) return NotFound();
        return Ok(category);
    }

    [HttpPost("categories")]
    public async Task<ActionResult> CreateCategory([FromBody] CreateDocumentCategoryDto dto)
    {
        EnsureIsAdminOrManager();
        var category = await _documentService.CreateCategoryAsync(dto);
        return CreatedAtAction(nameof(GetCategoryById), new { id = category.Id }, category);
    }

    [HttpPut("categories/{id}")]
    public async Task<ActionResult<DocumentCategoryDto>> UpdateCategory(int id, [FromBody] UpdateDocumentCategoryDto dto)
    {
        EnsureIsAdminOrManager();
        var category = await _documentService.UpdateCategoryAsync(id, dto);
        if (category == null) return NotFound();
        return Ok(category);
    }

    [HttpDelete("categories/{id}")]
    public async Task<ActionResult> DeleteCategory(int id)
    {
        EnsureIsAdminOrManager();
        var success = await _documentService.DeleteCategoryAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    // ============ Documents ============

    [HttpPost("search")]
    public async Task<ActionResult<DocumentSearchResultDto>> SearchDocuments([FromBody] DocumentSearchDto search)
    {
        return await ExecuteAsync(() => _documentService.SearchDocumentsAsync(search));
    }

    /// <summary>
    /// Get documents visible to current user (documents they own, uploaded, or are assigned to)
    /// Available to all authenticated users
    /// </summary>
    [HttpPost("my-documents")]
    [Authorize] // All authenticated users can access their own documents
    public async Task<ActionResult<DocumentSearchResultDto>> GetMyDocuments([FromBody] DocumentSearchDto search)
    {
        return await ExecuteAsync(() => _documentService.GetMyDocumentsAsync(CurrentUserId, search));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<EmployeeDocumentDto>> GetDocumentById(int id)
    {
        var document = await _documentService.GetDocumentByIdAsync(id);
        if (document == null) return NotFound();
        return Ok(document);
    }

    [HttpPost("upload")]
    public async Task<ActionResult> UploadDocument([FromForm] CreateEmployeeDocumentDto dto, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest(new { message = "No file provided" });

        using var stream = file.OpenReadStream();
        var document = await _documentService.CreateDocumentAsync(
            dto,
            stream,
            file.FileName,
            file.ContentType,
            CurrentUserId);

        return CreatedAtAction(nameof(GetDocumentById), new { id = document.Id }, document);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<EmployeeDocumentDto>> UpdateDocument(int id, [FromBody] UpdateEmployeeDocumentDto dto)
    {
        var document = await _documentService.UpdateDocumentAsync(id, dto, CurrentUserId);
        if (document == null) return NotFound();
        return Ok(document);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteDocument(int id)
    {
        EnsureIsAdminOrManager();
        var success = await _documentService.DeleteDocumentAsync(id);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpGet("{id}/download")]
    public async Task<ActionResult> DownloadDocument(int id)
    {
        var document = await _documentService.GetDocumentByIdAsync(id);
        if (document == null)
            return NotFound(new { message = "Document not found" });

        var fileData = await _documentService.DownloadDocumentAsync(id);
        return File(fileData, document.ContentType ?? "application/octet-stream", document.FileName);
    }

    // ============ Approval Workflow ============

    [HttpPost("{id}/approve")]
    public async Task<ActionResult<EmployeeDocumentDto>> ApproveDocument(int id, [FromBody] ApproveDocumentDto dto)
    {
        EnsureIsAdminOrManager();
        var document = await _documentService.ApproveDocumentAsync(id, CurrentUserId, dto.ApprovalNotes);
        if (document == null) return NotFound("Document not found or does not require approval");
        return Ok(document);
    }

    [HttpPost("{id}/reject")]
    public async Task<ActionResult<EmployeeDocumentDto>> RejectDocument(int id, [FromBody] RejectDocumentDto dto)
    {
        EnsureIsAdminOrManager();
        var document = await _documentService.RejectDocumentAsync(id, CurrentUserId, dto.RejectionReason);
        if (document == null) return NotFound("Document not found or does not require approval");
        return Ok(document);
    }

    // ============ Dashboard ============

    [HttpGet("dashboard")]
    public async Task<ActionResult<DocumentDashboardDto>> GetDashboard([FromQuery] int? departmentId = null)
    {
        return await ExecuteAsync(() => _documentService.GetDashboardAsync(departmentId));
    }

    // ============ GDPR Compliance ============

    [HttpGet("gdpr/compliance")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<GdprComplianceDto>> GetGdprCompliance()
    {
        EnsureIsAdmin();
        return await ExecuteAsync(() => _documentService.GetGdprComplianceAsync());
    }

    [HttpPost("gdpr/delete-user-data/{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> DeleteUserData(int userId)
    {
        EnsureIsAdmin();
        var deletedCount = await _documentService.ProcessDataDeletionAsync(userId);
        return Ok(new { DeletedDocuments = deletedCount, Message = $"Deleted {deletedCount} documents for user {userId}" });
    }
}
