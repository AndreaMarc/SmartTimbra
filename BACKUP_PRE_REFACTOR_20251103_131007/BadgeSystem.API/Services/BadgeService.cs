using BadgeSystem.API.Data;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class BadgeService
{
    private readonly ApplicationDbContext _context;

    public BadgeService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PhysicalBadge?> CreatePhysicalBadgeAsync(int userId, string badgeCode)
    {
        // Verifica che l'utente esista
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return null;

        // Verifica che il badge code non sia già in uso
        if (await _context.PhysicalBadges.AnyAsync(pb => pb.BadgeCode == badgeCode))
            return null;

        var badge = new PhysicalBadge
        {
            UserId = userId,
            BadgeCode = badgeCode,
            IsActive = true,
            AssignedAt = DateTime.UtcNow
        };

        _context.PhysicalBadges.Add(badge);
        await _context.SaveChangesAsync();

        return badge;
    }

    public async Task<List<PhysicalBadge>> GetUserPhysicalBadgesAsync(int userId)
    {
        return await _context.PhysicalBadges
            .Where(pb => pb.UserId == userId)
            .ToListAsync();
    }

    public async Task<PhysicalBadge?> GetPhysicalBadgeByCodeAsync(string badgeCode)
    {
        return await _context.PhysicalBadges
            .Include(pb => pb.User)
            .FirstOrDefaultAsync(pb => pb.BadgeCode == badgeCode && pb.IsActive);
    }

    public async Task<User?> GetUserByBadgeCodeAsync(string badgeCode)
    {
        // Cerca prima nei badge virtuali
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.BadgeCode == badgeCode && u.IsActive);

        if (user != null)
            return user;

        // Cerca nei badge fisici
        var physicalBadge = await _context.PhysicalBadges
            .Include(pb => pb.User)
            .FirstOrDefaultAsync(pb => pb.BadgeCode == badgeCode && pb.IsActive);

        return physicalBadge?.User;
    }

    public async Task<bool> DeactivatePhysicalBadgeAsync(int badgeId)
    {
        var badge = await _context.PhysicalBadges.FindAsync(badgeId);
        if (badge == null)
            return false;

        badge.IsActive = false;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<PhysicalBadge>> GetAllPhysicalBadgesAsync()
    {
        return await _context.PhysicalBadges
            .Include(pb => pb.User)
            .ToListAsync();
    }
}
