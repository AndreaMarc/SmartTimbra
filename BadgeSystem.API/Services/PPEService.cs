using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class PPEService
{
    private readonly ApplicationDbContext _context;
    private readonly PPEInventoryService? _inventoryService;

    public PPEService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Constructor con inventory service (per integrazioni avanzate)
    public PPEService(ApplicationDbContext context, PPEInventoryService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }

    // PPE Types

    public async Task<List<PPETypeDto>> GetAllPPETypesAsync(bool includeInactive = false)
    {
        var query = _context.PPETypes
            .Include(t => t.Items)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(t => t.IsActive);

        var types = await query.ToListAsync();

        return types.Select(t => new PPETypeDto
        {
            Id = t.Id,
            Name = t.Name,
            Description = t.Description,
            Category = t.Category,
            AverageLifespanMonths = t.AverageLifespanMonths,
            IsMandatory = t.IsMandatory,
            CertificationStandard = t.CertificationStandard,
            IsActive = t.IsActive,
            TotalItemsCount = t.Items.Count,
            AvailableItemsCount = t.Items.Count(i => i.Status == "InStock"),
            AssignedItemsCount = t.Items.Count(i => i.Status == "Assigned" || i.Status == "InUse")
        }).ToList();
    }

    public async Task<PPETypeDto?> GetPPETypeByIdAsync(int id)
    {
        var type = await _context.PPETypes
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (type == null) return null;

        return new PPETypeDto
        {
            Id = type.Id,
            Name = type.Name,
            Description = type.Description,
            Category = type.Category,
            AverageLifespanMonths = type.AverageLifespanMonths,
            IsMandatory = type.IsMandatory,
            CertificationStandard = type.CertificationStandard,
            IsActive = type.IsActive,
            TotalItemsCount = type.Items.Count,
            AvailableItemsCount = type.Items.Count(i => i.Status == "InStock"),
            AssignedItemsCount = type.Items.Count(i => i.Status == "Assigned" || i.Status == "InUse")
        };
    }

    public async Task<PPETypeDto> CreatePPETypeAsync(CreatePPETypeDto dto)
    {
        var type = new PPEType
        {
            Name = dto.Name,
            Description = dto.Description,
            Category = dto.Category,
            AverageLifespanMonths = dto.AverageLifespanMonths,
            IsMandatory = dto.IsMandatory,
            CertificationStandard = dto.CertificationStandard,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.PPETypes.Add(type);
        await _context.SaveChangesAsync();

        return (await GetPPETypeByIdAsync(type.Id))!;
    }

    public async Task<PPETypeDto?> UpdatePPETypeAsync(int id, UpdatePPETypeDto dto)
    {
        var type = await _context.PPETypes.FindAsync(id);
        if (type == null) return null;

        type.Name = dto.Name;
        type.Description = dto.Description;
        type.Category = dto.Category;
        type.AverageLifespanMonths = dto.AverageLifespanMonths;
        type.IsMandatory = dto.IsMandatory;
        type.CertificationStandard = dto.CertificationStandard;
        type.IsActive = dto.IsActive;
        type.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetPPETypeByIdAsync(id);
    }

    public async Task<bool> DeletePPETypeAsync(int id)
    {
        var type = await _context.PPETypes
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (type == null) return false;

        // Check if there are items
        if (type.Items.Any())
        {
            // Soft delete
            type.IsActive = false;
            type.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
        else
        {
            // Hard delete if no items
            _context.PPETypes.Remove(type);
            await _context.SaveChangesAsync();
        }

        return true;
    }

    // PPE Items

    public async Task<List<PPEItemDto>> GetAllPPEItemsAsync(int? typeId = null, string? status = null)
    {
        var query = _context.PPEItems
            .Include(i => i.PPEType)
            .Include(i => i.Assignments.Where(a => a.Status == "Active"))
                .ThenInclude(a => a.User)
                    .ThenInclude(u => u.Department)
            .AsQueryable();

        if (typeId.HasValue)
            query = query.Where(i => i.PPETypeId == typeId.Value);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(i => i.Status == status);

        var items = await query.ToListAsync();

        return items.Select(MapPPEItemToDto).ToList();
    }

    public async Task<PPEItemDto?> GetPPEItemByIdAsync(int id)
    {
        var item = await _context.PPEItems
            .Include(i => i.PPEType)
            .Include(i => i.Assignments.Where(a => a.Status == "Active"))
                .ThenInclude(a => a.User)
                    .ThenInclude(u => u.Department)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item == null) return null;

        return MapPPEItemToDto(item);
    }

    public async Task<PPEItemDto> CreatePPEItemAsync(CreatePPEItemDto dto)
    {
        var item = new PPEItem
        {
            PPETypeId = dto.PPETypeId,
            SerialNumber = dto.SerialNumber,
            Size = dto.Size,
            Brand = dto.Brand,
            Model = dto.Model,
            PurchaseDate = dto.PurchaseDate,
            PurchaseCost = dto.PurchaseCost,
            ExpiryDate = dto.ExpiryDate,
            Status = "InStock",
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.PPEItems.Add(item);
        await _context.SaveChangesAsync();

        return (await GetPPEItemByIdAsync(item.Id))!;
    }

    public async Task<PPEItemDto?> UpdatePPEItemAsync(int id, UpdatePPEItemDto dto)
    {
        var item = await _context.PPEItems.FindAsync(id);
        if (item == null) return null;

        item.Size = dto.Size;
        item.Brand = dto.Brand;
        item.Model = dto.Model;
        item.PurchaseDate = dto.PurchaseDate;
        item.PurchaseCost = dto.PurchaseCost;
        item.ExpiryDate = dto.ExpiryDate;
        item.Status = dto.Status;
        item.Notes = dto.Notes;
        item.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetPPEItemByIdAsync(id);
    }

    // PPE Assignments

    public async Task<List<PPEAssignmentDto>> GetAssignmentsByUserAsync(int userId, bool activeOnly = true)
    {
        var query = _context.PPEAssignments
            .Include(a => a.PPEItem)
                .ThenInclude(i => i.PPEType)
            .Include(a => a.User)
                .ThenInclude(u => u.Department)
            .Include(a => a.AssignedBy)
            .Where(a => a.UserId == userId);

        if (activeOnly)
            query = query.Where(a => a.Status == "Active");

        var assignments = await query.OrderByDescending(a => a.AssignedDate).ToListAsync();

        return assignments.Select(MapPPEAssignmentToDto).ToList();
    }

    public async Task<PPEAssignmentDto> AssignPPEAsync(CreatePPEAssignmentDto dto, int assignedById)
    {
        var item = await _context.PPEItems.FindAsync(dto.PPEItemId);
        if (item == null)
            throw new Exception("PPE Item not found");

        if (item.Status != "InStock")
            throw new Exception("PPE Item is not available for assignment");

        var assignment = new PPEAssignment
        {
            PPEItemId = dto.PPEItemId,
            UserId = dto.UserId,
            AssignedDate = DateTime.UtcNow,
            ExpectedReturnDate = dto.ExpectedReturnDate,
            Status = "Active",
            ConditionAtIssue = dto.ConditionAtIssue,
            Notes = dto.Notes,
            AssignedById = assignedById,
            CreatedAt = DateTime.UtcNow
        };

        item.Status = "Assigned";
        item.UpdatedAt = DateTime.UtcNow;

        _context.PPEAssignments.Add(assignment);
        await _context.SaveChangesAsync();

        // Decrementa inventory se servizio disponibile
        if (_inventoryService != null)
        {
            try
            {
                var user = await _context.Users.FindAsync(dto.UserId);
                await _inventoryService.AdjustInventoryAsync(
                    item.PPETypeId,
                    item.Size,
                    -1,
                    $"Assegnato a {user?.FullName ?? "Utente"}"
                );
            }
            catch (Exception ex)
            {
                // Log errore ma non bloccare assegnazione
                Console.WriteLine($"Warning: Could not adjust inventory: {ex.Message}");
            }
        }

        return (await GetAssignmentByIdAsync(assignment.Id))!;
    }

    public async Task<PPEAssignmentDto?> ReturnPPEAsync(int assignmentId, ReturnPPEDto dto)
    {
        var assignment = await _context.PPEAssignments
            .Include(a => a.PPEItem)
            .FirstOrDefaultAsync(a => a.Id == assignmentId);

        if (assignment == null) return null;

        assignment.ReturnedDate = DateTime.UtcNow;
        assignment.ConditionAtReturn = dto.ConditionAtReturn;
        assignment.Status = "Returned";

        if (!string.IsNullOrEmpty(dto.Notes))
            assignment.Notes = dto.Notes;

        // Update item status based on condition
        if (dto.ConditionAtReturn == "Damaged")
            assignment.PPEItem.Status = "Damaged";
        else
            assignment.PPEItem.Status = "InStock";

        assignment.PPEItem.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Incrementa inventory se item riutilizzabile e servizio disponibile
        if (_inventoryService != null)
        {
            if (dto.ConditionAtReturn == "Good" || dto.ConditionAtReturn == "Fair")
            {
                try
                {
                    var user = await _context.Users.FindAsync(assignment.UserId);
                    await _inventoryService.AdjustInventoryAsync(
                        assignment.PPEItem.PPETypeId,
                        assignment.PPEItem.Size,
                        +1,
                        $"Restituito da {user?.FullName ?? "Utente"}"
                    );
                }
                catch (Exception ex)
                {
                    // Log errore ma non bloccare restituzione
                    Console.WriteLine($"Warning: Could not adjust inventory: {ex.Message}");
                }
            }
        }

        return await GetAssignmentByIdAsync(assignmentId);
    }

    public async Task<PPEAssignmentDto?> AcknowledgePPEAsync(int assignmentId)
    {
        var assignment = await _context.PPEAssignments.FindAsync(assignmentId);
        if (assignment == null) return null;

        assignment.IsAcknowledged = true;
        assignment.AcknowledgedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetAssignmentByIdAsync(assignmentId);
    }

    private async Task<PPEAssignmentDto?> GetAssignmentByIdAsync(int id)
    {
        var assignment = await _context.PPEAssignments
            .Include(a => a.PPEItem)
                .ThenInclude(i => i.PPEType)
            .Include(a => a.User)
                .ThenInclude(u => u.Department)
            .Include(a => a.AssignedBy)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (assignment == null) return null;

        return MapPPEAssignmentToDto(assignment);
    }

    // Dashboard

    public async Task<PPEDashboardDto> GetDashboardAsync()
    {
        var totalTypes = await _context.PPETypes.CountAsync(t => t.IsActive);
        var totalItems = await _context.PPEItems.CountAsync();
        var availableItems = await _context.PPEItems.CountAsync(i => i.Status == "InStock");
        var assignedItems = await _context.PPEItems.CountAsync(i => i.Status == "Assigned" || i.Status == "InUse");
        var damagedItems = await _context.PPEItems.CountAsync(i => i.Status == "Damaged");

        var today = DateTime.UtcNow.Date;
        var expiringThreshold = today.AddDays(30);

        var expiringItems = await _context.PPEItems
            .Include(i => i.PPEType)
            .Include(i => i.Assignments.Where(a => a.Status == "Active"))
                .ThenInclude(a => a.User)
                    .ThenInclude(u => u.Department)
            .Where(i => i.ExpiryDate.HasValue && i.ExpiryDate <= expiringThreshold && i.ExpiryDate >= today)
            .OrderBy(i => i.ExpiryDate)
            .Take(10)
            .ToListAsync();

        var recentAssignments = await _context.PPEAssignments
            .Include(a => a.PPEItem)
                .ThenInclude(i => i.PPEType)
            .Include(a => a.User)
                .ThenInclude(u => u.Department)
            .Include(a => a.AssignedBy)
            .OrderByDescending(a => a.AssignedDate)
            .Take(10)
            .ToListAsync();

        return new PPEDashboardDto
        {
            TotalTypes = totalTypes,
            TotalItems = totalItems,
            AvailableItems = availableItems,
            AssignedItems = assignedItems,
            ExpiringItems = expiringItems.Count,
            DamagedItems = damagedItems,
            ExpiringItemsList = expiringItems.Select(MapPPEItemToDto).ToList(),
            RecentAssignments = recentAssignments.Select(MapPPEAssignmentToDto).ToList()
        };
    }

    // Helper methods

    private PPEItemDto MapPPEItemToDto(PPEItem item)
    {
        var daysUntilExpiry = item.ExpiryDate.HasValue
            ? (int?)(item.ExpiryDate.Value.Date - DateTime.UtcNow.Date).TotalDays
            : null;

        var currentAssignment = item.Assignments.FirstOrDefault(a => a.Status == "Active");

        return new PPEItemDto
        {
            Id = item.Id,
            PPETypeId = item.PPETypeId,
            PPETypeName = item.PPEType.Name,
            PPETypeCategory = item.PPEType.Category,
            SerialNumber = item.SerialNumber,
            Size = item.Size,
            Brand = item.Brand,
            Model = item.Model,
            PurchaseDate = item.PurchaseDate,
            PurchaseCost = item.PurchaseCost,
            ExpiryDate = item.ExpiryDate,
            Status = item.Status,
            Notes = item.Notes,
            DaysUntilExpiry = daysUntilExpiry,
            IsExpiringSoon = daysUntilExpiry.HasValue && daysUntilExpiry <= 30 && daysUntilExpiry > 0,
            CurrentAssignment = currentAssignment != null ? MapPPEAssignmentToDto(currentAssignment) : null
        };
    }

    private PPEAssignmentDto MapPPEAssignmentToDto(PPEAssignment assignment)
    {
        var daysAssigned = assignment.Status == "Active"
            ? (int?)(DateTime.UtcNow.Date - assignment.AssignedDate.Date).TotalDays
            : assignment.ReturnedDate.HasValue
                ? (int?)(assignment.ReturnedDate.Value.Date - assignment.AssignedDate.Date).TotalDays
                : null;

        return new PPEAssignmentDto
        {
            Id = assignment.Id,
            PPEItemId = assignment.PPEItemId,
            PPEItemSerialNumber = assignment.PPEItem.SerialNumber,
            PPETypeName = assignment.PPEItem.PPEType.Name,
            UserId = assignment.UserId,
            UserFullName = assignment.User.FullName,
            DepartmentName = assignment.User.Department?.Name,
            AssignedDate = assignment.AssignedDate,
            ExpectedReturnDate = assignment.ExpectedReturnDate,
            ReturnedDate = assignment.ReturnedDate,
            Status = assignment.Status,
            ConditionAtIssue = assignment.ConditionAtIssue,
            ConditionAtReturn = assignment.ConditionAtReturn,
            IsAcknowledged = assignment.IsAcknowledged,
            AcknowledgedAt = assignment.AcknowledgedAt,
            Notes = assignment.Notes,
            AssignedByName = assignment.AssignedBy?.FullName,
            DaysAssigned = daysAssigned
        };
    }
}
