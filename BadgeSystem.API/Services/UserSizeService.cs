using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class UserSizeService
{
    private readonly ApplicationDbContext _context;
    private readonly PPENotificationService _notificationService;

    public UserSizeService(ApplicationDbContext context, PPENotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<List<UserSizeDto>> GetUserSizesAsync(int userId)
    {
        var sizes = await _context.UserSizes
            .Include(s => s.PPEType)
            .Include(s => s.User)
            .Where(s => s.UserId == userId)
            .ToListAsync();

        return sizes.Select(MapSizeToDto).ToList();
    }

    public async Task<UserSizeDto?> GetUserSizeByTypeAsync(int userId, int ppeTypeId)
    {
        var size = await _context.UserSizes
            .Include(s => s.PPEType)
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.UserId == userId && s.PPETypeId == ppeTypeId);

        return size == null ? null : MapSizeToDto(size);
    }

    public async Task<SizeFormStatusDto> GetSizeFormStatusAsync(int userId)
    {
        var user = await _context.Users
            .Include(u => u.UserSizes)
                .ThenInclude(s => s.PPEType)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new KeyNotFoundException("Utente non trovato");

        var mandatoryTypes = await _context.PPETypes
            .Where(t => t.IsMandatory && t.IsActive)
            .Include(t => t.Items)
            .ToListAsync();

        var currentSizes = user.UserSizes.Select(s => MapSizeToDto(s)).ToList();

        return new SizeFormStatusDto
        {
            HasCompletedSizeForm = user.HasCompletedSizeForm,
            SizeFormCompletedAt = user.SizeFormCompletedAt,
            CurrentSizes = currentSizes,
            MandatoryTypes = mandatoryTypes.Select(t => new PPETypeDto
            {
                Id = t.Id,
                Name = t.Name,
                Description = t.Description,
                Category = t.Category,
                IsMandatory = t.IsMandatory,
                IsActive = t.IsActive,
                MinimumStockLevel = t.MinimumStockLevel,
                ReorderPoint = t.ReorderPoint,
                TotalItemsCount = t.Items.Count,
                AvailableItemsCount = t.Items.Count(i => i.Status == "InStock"),
                AssignedItemsCount = t.Items.Count(i => i.Status == "Assigned" || i.Status == "InUse")
            }).ToList()
        };
    }

    public async Task<UserSizeDto> CreateOrUpdateUserSizeAsync(int userId, CreateUserSizeDto dto)
    {
        var existingSize = await _context.UserSizes
            .FirstOrDefaultAsync(s => s.UserId == userId && s.PPETypeId == dto.PPETypeId);

        if (existingSize != null)
        {
            // Update existing
            existingSize.Size = dto.Size;
            existingSize.Notes = dto.Notes;
            existingSize.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new
            var newSize = new UserSize
            {
                UserId = userId,
                PPETypeId = dto.PPETypeId,
                Size = dto.Size,
                Notes = dto.Notes,
                RecordedAt = DateTime.UtcNow
            };
            _context.UserSizes.Add(newSize);
        }

        await _context.SaveChangesAsync();

        // Send notification to managers about new size entry
        var user = await _context.Users.FindAsync(userId);
        var ppeType = await _context.PPETypes.FindAsync(dto.PPETypeId);

        if (existingSize == null)
        {
            await _notificationService.CreateNotificationAsync(new CreatePPENotificationDto
            {
                Type = "NewSizeEntry",
                UserId = null, // Broadcast to managers
                Message = $"Nuova taglia inserita: {user?.FullName} - {ppeType?.Name} = {dto.Size}",
                Priority = "Low"
            });
        }

        return (await GetUserSizeByTypeAsync(userId, dto.PPETypeId))!;
    }

    public async Task<bool> SubmitSizeFormAsync(int userId, SizeFormSubmissionDto dto)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            throw new KeyNotFoundException("Utente non trovato");

        if (user.HasCompletedSizeForm)
            throw new InvalidOperationException("Il modulo taglie è già stato completato");

        // Get mandatory types
        var mandatoryTypes = await _context.PPETypes
            .Where(t => t.IsMandatory && t.IsActive)
            .ToListAsync();

        // Validate that all mandatory types have a size
        var mandatoryTypeIds = mandatoryTypes.Select(t => t.Id).ToHashSet();
        var providedTypeIds = dto.Sizes.Select(s => s.PPETypeId).ToHashSet();

        var missingTypes = mandatoryTypeIds.Except(providedTypeIds).ToList();
        if (missingTypes.Any())
        {
            var missingTypeNames = mandatoryTypes
                .Where(t => missingTypes.Contains(t.Id))
                .Select(t => t.Name)
                .ToList();

            throw new InvalidOperationException(
                $"Mancano le taglie per i seguenti DPI obbligatori: {string.Join(", ", missingTypeNames)}");
        }

        // Create all sizes
        foreach (var sizeDto in dto.Sizes)
        {
            var size = new UserSize
            {
                UserId = userId,
                PPETypeId = sizeDto.PPETypeId,
                Size = sizeDto.Size,
                Notes = sizeDto.Notes,
                RecordedAt = DateTime.UtcNow
            };
            _context.UserSizes.Add(size);
        }

        // Mark form as completed
        user.HasCompletedSizeForm = true;
        user.SizeFormCompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Notify managers
        await _notificationService.CreateNotificationAsync(new CreatePPENotificationDto
        {
            Type = "SizeFormCompleted",
            UserId = null, // Broadcast to managers
            Message = $"{user.FullName} ha completato il modulo taglie DPI",
            Priority = "Normal"
        });

        return true;
    }

    public async Task<UserSizeDto> UpdateUserSizeAsync(int userId, int ppeTypeId, UpdateUserSizeDto dto)
    {
        var size = await _context.UserSizes
            .FirstOrDefaultAsync(s => s.UserId == userId && s.PPETypeId == ppeTypeId);

        if (size == null)
            throw new KeyNotFoundException("Taglia non trovata");

        size.Size = dto.Size;
        size.Notes = dto.Notes;
        size.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetUserSizeByTypeAsync(userId, ppeTypeId))!;
    }

    public async Task<bool> DeleteUserSizeAsync(int userId, int ppeTypeId)
    {
        var size = await _context.UserSizes
            .FirstOrDefaultAsync(s => s.UserId == userId && s.PPETypeId == ppeTypeId);

        if (size == null)
            return false;

        _context.UserSizes.Remove(size);
        await _context.SaveChangesAsync();

        return true;
    }

    private UserSizeDto MapSizeToDto(UserSize size)
    {
        return new UserSizeDto
        {
            Id = size.Id,
            UserId = size.UserId,
            UserFullName = size.User?.FullName ?? "",
            PPETypeId = size.PPETypeId,
            PPETypeName = size.PPEType?.Name ?? "",
            PPETypeCategory = size.PPEType?.Category ?? "",
            Size = size.Size,
            RecordedAt = size.RecordedAt,
            UpdatedAt = size.UpdatedAt,
            Notes = size.Notes
        };
    }
}
