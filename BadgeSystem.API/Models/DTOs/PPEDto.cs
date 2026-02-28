namespace BadgeSystem.API.Models.DTOs;

public class PPETypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public int? AverageLifespanMonths { get; set; }
    public bool IsMandatory { get; set; }
    public string? CertificationStandard { get; set; }
    public int? MinimumStockLevel { get; set; }
    public int? ReorderPoint { get; set; }
    public bool IsActive { get; set; }
    public int TotalItemsCount { get; set; }
    public int AvailableItemsCount { get; set; }
    public int AssignedItemsCount { get; set; }
}

public class PPEItemDto
{
    public int Id { get; set; }
    public int PPETypeId { get; set; }
    public string PPETypeName { get; set; } = string.Empty;
    public string PPETypeCategory { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string? Size { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public int? DaysUntilExpiry { get; set; }
    public bool IsExpiringSoon { get; set; }
    public PPEAssignmentDto? CurrentAssignment { get; set; }
}

public class PPEAssignmentDto
{
    public int Id { get; set; }
    public int PPEItemId { get; set; }
    public string PPEItemSerialNumber { get; set; } = string.Empty;
    public string PPETypeName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public DateTime AssignedDate { get; set; }
    public DateTime? ExpectedReturnDate { get; set; }
    public DateTime? ReturnedDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ConditionAtIssue { get; set; }
    public string? ConditionAtReturn { get; set; }
    public bool IsAcknowledged { get; set; }
    public DateTime? AcknowledgedAt { get; set; }
    public string? Notes { get; set; }
    public string? AssignedByName { get; set; }
    public int? DaysAssigned { get; set; }
}

public class CreatePPETypeDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public int? AverageLifespanMonths { get; set; }
    public bool IsMandatory { get; set; }
    public string? CertificationStandard { get; set; }
    public int? MinimumStockLevel { get; set; }
    public int? ReorderPoint { get; set; }
}

public class UpdatePPETypeDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Category { get; set; } = string.Empty;
    public int? AverageLifespanMonths { get; set; }
    public bool IsMandatory { get; set; }
    public string? CertificationStandard { get; set; }
    public int? MinimumStockLevel { get; set; }
    public int? ReorderPoint { get; set; }
    public bool IsActive { get; set; }
}

public class CreatePPEItemDto
{
    public int PPETypeId { get; set; }
    public string SerialNumber { get; set; } = string.Empty;
    public string? Size { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? Notes { get; set; }
}

public class UpdatePPEItemDto
{
    public string? Size { get; set; }
    public string? Brand { get; set; }
    public string? Model { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal? PurchaseCost { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class CreatePPEAssignmentDto
{
    public int PPEItemId { get; set; }
    public int UserId { get; set; }
    public DateTime? ExpectedReturnDate { get; set; }
    public string? ConditionAtIssue { get; set; } = "New";
    public string? Notes { get; set; }
}

public class ReturnPPEDto
{
    public string? ConditionAtReturn { get; set; }
    public string? Notes { get; set; }
}

public class PPEDashboardDto
{
    public int TotalTypes { get; set; }
    public int TotalItems { get; set; }
    public int AvailableItems { get; set; }
    public int AssignedItems { get; set; }
    public int ExpiringItems { get; set; }
    public int DamagedItems { get; set; }
    public int PendingRequests { get; set; }
    public int LowStockAlerts { get; set; }
    public List<PPEItemDto> ExpiringItemsList { get; set; } = new();
    public List<PPEAssignmentDto> RecentAssignments { get; set; } = new();
    public List<PPERequestDto> PendingRequestsList { get; set; } = new();
    public List<PPEInventoryDto> LowStockItemsList { get; set; } = new();
}

// ==================== PPE REQUEST DTOs ====================

public class PPERequestDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public string? DepartmentName { get; set; }
    public int PPETypeId { get; set; }
    public string PPETypeName { get; set; } = string.Empty;
    public string PPETypeCategory { get; set; } = string.Empty;
    public string? Size { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string TicketNumber { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public int? ApprovedByUserId { get; set; }
    public string? ApprovedByName { get; set; }
    public string? RejectionReason { get; set; }
    public int? FulfilledByAssignmentId { get; set; }
    public DateTime? FulfilledDate { get; set; }
    public string? Notes { get; set; }
    public int DaysPending { get; set; }
}

public class CreatePPERequestDto
{
    public int PPETypeId { get; set; }
    public string? Size { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class ApproveRejectPPERequestDto
{
    public string? RejectionReason { get; set; }
    public string? Notes { get; set; }
}

public class FulfillPPERequestDto
{
    public int PPEItemId { get; set; }
    public string? ConditionAtIssue { get; set; } = "New";
    public string? Notes { get; set; }
}

public class PPERequestStatsDto
{
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public int TotalRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public int PendingRequests { get; set; }
    public DateTime? LastRequestDate { get; set; }
    public int RequestsLast30Days { get; set; }
}

// ==================== USER SIZE DTOs ====================

public class UserSizeDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserFullName { get; set; } = string.Empty;
    public int PPETypeId { get; set; }
    public string PPETypeName { get; set; } = string.Empty;
    public string PPETypeCategory { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? Notes { get; set; }
}

public class CreateUserSizeDto
{
    public int PPETypeId { get; set; }
    public string Size { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class UpdateUserSizeDto
{
    public string Size { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class SizeFormSubmissionDto
{
    public List<CreateUserSizeDto> Sizes { get; set; } = new();
}

public class SizeFormStatusDto
{
    public bool HasCompletedSizeForm { get; set; }
    public DateTime? SizeFormCompletedAt { get; set; }
    public List<UserSizeDto> CurrentSizes { get; set; } = new();
    public List<PPETypeDto> MandatoryTypes { get; set; } = new();
}

// ==================== INVENTORY DTOs ====================

public class PPEInventoryDto
{
    public int Id { get; set; }
    public int PPETypeId { get; set; }
    public string PPETypeName { get; set; } = string.Empty;
    public string PPETypeCategory { get; set; } = string.Empty;
    public string? Size { get; set; }
    public int QuantityInStock { get; set; }
    public int QuantityOnOrder { get; set; }
    public int QuantityAssigned { get; set; }
    public int QuantityAvailable { get; set; }
    public int TotalQuantity => QuantityInStock; // Alias for frontend compatibility
    public DateTime? LastStockCheck { get; set; }
    public int? MinimumStockLevel { get; set; }
    public int? ReorderPoint { get; set; }
    public int? MinimumStockPercentage => MinimumStockLevel.HasValue && TotalQuantity > 0 ? (MinimumStockLevel.Value * 100 / TotalQuantity) : null;
    public int? ReorderStockPercentage => ReorderPoint.HasValue && TotalQuantity > 0 ? (ReorderPoint.Value * 100 / TotalQuantity) : null;
    public bool IsLowStock { get; set; }
    public bool NeedsReorder { get; set; }
    public string? Notes { get; set; }
}

public class CreatePPEInventoryDto
{
    public int PPETypeId { get; set; }
    public string? Size { get; set; }
    public int QuantityInStock { get; set; }
    public int QuantityOnOrder { get; set; } = 0;
    public string? Notes { get; set; }
}

public class UpdatePPEInventoryDto
{
    public int QuantityInStock { get; set; }
    public int QuantityOnOrder { get; set; }
    public string? Notes { get; set; }
}

// ==================== NOTIFICATION DTOs ====================

public class PPENotificationDto
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string? UserFullName { get; set; }
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReadAt { get; set; }
    public string Priority { get; set; } = string.Empty;

    // Optional related entities info
    public int? PPEItemId { get; set; }
    public string? PPEItemSerialNumber { get; set; }
    public int? PPEAssignmentId { get; set; }
    public int? PPERequestId { get; set; }
    public string? PPERequestTicketNumber { get; set; }
}

public class CreatePPENotificationDto
{
    public string Type { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string Priority { get; set; } = "Normal";
    public int? PPEItemId { get; set; }
    public int? PPEAssignmentId { get; set; }
    public int? PPERequestId { get; set; }
}

public class NotificationSummaryDto
{
    public int TotalCount { get; set; }
    public int UnreadCount { get; set; }
    public int HighPriorityCount { get; set; }
    public List<PPENotificationDto> RecentNotifications { get; set; } = new();
}

// ==================== IMPORT DTOs ====================

public class ImportResultDto
{
    public bool Success { get; set; }
    public int TotalRows { get; set; }
    public int SuccessfulImports { get; set; }
    public int FailedImports { get; set; }
    public List<string> Errors { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}

public class ImportEmployeeDto
{
    public string? BadgeCode { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Department { get; set; }
    public string? Role { get; set; }
}

public class ImportSizeDto
{
    public string? BadgeCode { get; set; }
    public string? PPETypeName { get; set; }
    public string? Size { get; set; }
}
