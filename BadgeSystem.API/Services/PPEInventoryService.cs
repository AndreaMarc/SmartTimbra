using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class PPEInventoryService
{
    private readonly ApplicationDbContext _context;
    private readonly PPENotificationService _notificationService;

    public PPEInventoryService(ApplicationDbContext context, PPENotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<List<PPEInventoryDto>> GetAllInventoryAsync(int? ppeTypeId = null, bool lowStockOnly = false)
    {
        var query = _context.PPEInventories
            .Include(i => i.PPEType)
            .AsQueryable();

        if (ppeTypeId.HasValue)
            query = query.Where(i => i.PPETypeId == ppeTypeId.Value);

        var inventories = await query.ToListAsync();

        var dtos = await Task.WhenAll(inventories.Select(async i => await MapInventoryToDtoAsync(i)));

        if (lowStockOnly)
            dtos = dtos.Where(d => d.IsLowStock).ToArray();

        return dtos.ToList();
    }

    public async Task<PPEInventoryDto?> GetInventoryByIdAsync(int id)
    {
        var inventory = await _context.PPEInventories
            .Include(i => i.PPEType)
            .FirstOrDefaultAsync(i => i.Id == id);

        return inventory == null ? null : await MapInventoryToDtoAsync(inventory);
    }

    public async Task<PPEInventoryDto?> GetInventoryByTypeAndSizeAsync(int ppeTypeId, string? size)
    {
        var inventory = await _context.PPEInventories
            .Include(i => i.PPEType)
            .FirstOrDefaultAsync(i => i.PPETypeId == ppeTypeId &&
                                     (i.Size == size || (i.Size == null && size == null)));

        return inventory == null ? null : await MapInventoryToDtoAsync(inventory);
    }

    public async Task<PPEInventoryDto> CreateInventoryAsync(CreatePPEInventoryDto dto)
    {
        // Check if inventory already exists for this type/size
        var existing = await _context.PPEInventories
            .FirstOrDefaultAsync(i => i.PPETypeId == dto.PPETypeId &&
                                     (i.Size == dto.Size || (i.Size == null && dto.Size == null)));

        if (existing != null)
            throw new InvalidOperationException("Esiste già un inventario per questo tipo DPI e taglia");

        var inventory = new PPEInventory
        {
            PPETypeId = dto.PPETypeId,
            Size = dto.Size,
            QuantityInStock = dto.QuantityInStock,
            QuantityOnOrder = dto.QuantityOnOrder,
            QuantityAssigned = await CalculateAssignedQuantityAsync(dto.PPETypeId, dto.Size),
            LastStockCheck = DateTime.UtcNow,
            Notes = dto.Notes
        };

        _context.PPEInventories.Add(inventory);
        await _context.SaveChangesAsync();

        // Check if low stock and notify
        await CheckAndNotifyLowStockAsync(inventory.Id);

        return (await GetInventoryByIdAsync(inventory.Id))!;
    }

    public async Task<PPEInventoryDto> UpdateInventoryAsync(int id, UpdatePPEInventoryDto dto)
    {
        var inventory = await _context.PPEInventories
            .Include(i => i.PPEType)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (inventory == null)
            throw new KeyNotFoundException("Inventario non trovato");

        var oldQuantityInStock = inventory.QuantityInStock;

        inventory.QuantityInStock = dto.QuantityInStock;
        inventory.QuantityOnOrder = dto.QuantityOnOrder;
        inventory.Notes = dto.Notes;
        inventory.UpdatedAt = DateTime.UtcNow;
        inventory.LastStockCheck = DateTime.UtcNow;

        // Recalculate assigned quantity
        inventory.QuantityAssigned = await CalculateAssignedQuantityAsync(inventory.PPETypeId, inventory.Size);

        await _context.SaveChangesAsync();

        // Check if stock changed significantly or became low
        if (oldQuantityInStock != dto.QuantityInStock)
        {
            await CheckAndNotifyLowStockAsync(id);
        }

        return (await GetInventoryByIdAsync(id))!;
    }

    public async Task<bool> AdjustInventoryAsync(int ppeTypeId, string? size, int quantityChange, string reason)
    {
        var inventory = await _context.PPEInventories
            .FirstOrDefaultAsync(i => i.PPETypeId == ppeTypeId &&
                                     (i.Size == size || (i.Size == null && size == null)));

        if (inventory == null)
        {
            // Create if doesn't exist
            inventory = new PPEInventory
            {
                PPETypeId = ppeTypeId,
                Size = size,
                QuantityInStock = Math.Max(0, quantityChange),
                QuantityOnOrder = 0,
                QuantityAssigned = await CalculateAssignedQuantityAsync(ppeTypeId, size),
                LastStockCheck = DateTime.UtcNow,
                Notes = reason
            };
            _context.PPEInventories.Add(inventory);
        }
        else
        {
            inventory.QuantityInStock = Math.Max(0, inventory.QuantityInStock + quantityChange);
            inventory.UpdatedAt = DateTime.UtcNow;
            inventory.LastStockCheck = DateTime.UtcNow;
            inventory.Notes = $"{inventory.Notes ?? ""}\n{DateTime.UtcNow:yyyy-MM-dd}: {reason} ({quantityChange:+#;-#;0})".Trim();
        }

        await _context.SaveChangesAsync();

        if (quantityChange < 0)
        {
            await CheckAndNotifyLowStockAsync(inventory.Id);
        }

        return true;
    }

    public async Task<List<PPEInventoryDto>> GetLowStockAlertsAsync()
    {
        var inventories = await _context.PPEInventories
            .Include(i => i.PPEType)
            .ToListAsync();

        var dtos = await Task.WhenAll(inventories.Select(async i => await MapInventoryToDtoAsync(i)));

        return dtos.Where(d => d.IsLowStock || d.NeedsReorder).ToList();
    }

    public async Task SyncInventoryWithItemsAsync(int? ppeTypeId = null)
    {
        var query = _context.PPEInventories.Include(i => i.PPEType).AsQueryable();

        if (ppeTypeId.HasValue)
            query = query.Where(i => i.PPETypeId == ppeTypeId.Value);

        var inventories = await query.ToListAsync();

        foreach (var inventory in inventories)
        {
            inventory.QuantityAssigned = await CalculateAssignedQuantityAsync(inventory.PPETypeId, inventory.Size);
            inventory.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
    }

    private async Task<int> CalculateAssignedQuantityAsync(int ppeTypeId, string? size)
    {
        var assignedCount = await _context.PPEAssignments
            .Include(a => a.PPEItem)
            .Where(a => a.PPEItem.PPETypeId == ppeTypeId &&
                       (a.PPEItem.Size == size || (a.PPEItem.Size == null && size == null)) &&
                       a.Status == "Active")
            .CountAsync();

        return assignedCount;
    }

    public async Task CheckAndNotifyLowStockAsync(int inventoryId)
    {
        var inventory = await _context.PPEInventories
            .Include(i => i.PPEType)
            .FirstOrDefaultAsync(i => i.Id == inventoryId);

        if (inventory == null) return;

        var minLevel = inventory.PPEType.MinimumStockLevel ?? 0;
        var reorderPoint = inventory.PPEType.ReorderPoint ?? 0;
        var available = inventory.QuantityInStock - inventory.QuantityAssigned;

        if (minLevel > 0 && available <= minLevel)
        {
            // Low stock alert
            var sizeInfo = string.IsNullOrEmpty(inventory.Size) ? "" : $" (Taglia: {inventory.Size})";
            await _notificationService.CreateNotificationAsync(new CreatePPENotificationDto
            {
                Type = "LowStock",
                UserId = null, // Broadcast to managers
                Message = $"ALERT Scorte basse: {inventory.PPEType.Name}{sizeInfo} - Disponibili: {available}, Minimo: {minLevel}",
                Priority = "High"
            });
        }
        else if (reorderPoint > 0 && available <= reorderPoint)
        {
            // Reorder point reached
            var sizeInfo = string.IsNullOrEmpty(inventory.Size) ? "" : $" (Taglia: {inventory.Size})";
            await _notificationService.CreateNotificationAsync(new CreatePPENotificationDto
            {
                Type = "ReorderNeeded",
                UserId = null, // Broadcast to managers
                Message = $"Riordino necessario: {inventory.PPEType.Name}{sizeInfo} - Disponibili: {available}, Punto riordino: {reorderPoint}",
                Priority = "Normal"
            });
        }
    }

    private async Task<PPEInventoryDto> MapInventoryToDtoAsync(PPEInventory inventory)
    {
        var available = inventory.QuantityInStock - inventory.QuantityAssigned;
        var minLevel = inventory.PPEType.MinimumStockLevel ?? 0;
        var reorderPoint = inventory.PPEType.ReorderPoint ?? 0;

        return new PPEInventoryDto
        {
            Id = inventory.Id,
            PPETypeId = inventory.PPETypeId,
            PPETypeName = inventory.PPEType?.Name ?? "",
            PPETypeCategory = inventory.PPEType?.Category ?? "",
            Size = inventory.Size,
            QuantityInStock = inventory.QuantityInStock,
            QuantityOnOrder = inventory.QuantityOnOrder,
            QuantityAssigned = inventory.QuantityAssigned,
            QuantityAvailable = available,
            LastStockCheck = inventory.LastStockCheck,
            MinimumStockLevel = inventory.PPEType.MinimumStockLevel,
            ReorderPoint = inventory.PPEType.ReorderPoint,
            IsLowStock = minLevel > 0 && available <= minLevel,
            NeedsReorder = reorderPoint > 0 && available <= reorderPoint && inventory.QuantityOnOrder == 0,
            Notes = inventory.Notes
        };
    }
}
