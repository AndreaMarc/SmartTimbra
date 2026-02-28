using BadgeSystem.API.Data;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Services;

public class SiteService
{
    private readonly ApplicationDbContext _context;

    public SiteService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SiteDto>> GetAllSitesAsync(bool includeInactive = false)
    {
        var query = _context.Sites
            .Include(s => s.SiteManager)
            .AsQueryable();

        if (!includeInactive)
            query = query.Where(s => s.IsActive);

        var sites = await query
            .OrderBy(s => s.Name)
            .ToListAsync();

        var siteDtos = new List<SiteDto>();

        foreach (var site in sites)
        {
            var employeeCount = await _context.UserSites
                .CountAsync(us => us.SiteId == site.Id && us.EffectiveTo == null);

            var vehicleCount = await _context.Vehicles
                .CountAsync(v => v.CurrentSiteId == site.Id && v.IsActive);

            siteDtos.Add(MapToDto(site, employeeCount, vehicleCount));
        }

        return siteDtos;
    }

    public async Task<SiteDto?> GetSiteByIdAsync(int id)
    {
        var site = await _context.Sites
            .Include(s => s.SiteManager)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (site == null)
            return null;

        var employeeCount = await _context.UserSites
            .CountAsync(us => us.SiteId == id && us.EffectiveTo == null);

        var vehicleCount = await _context.Vehicles
            .CountAsync(v => v.CurrentSiteId == id && v.IsActive);

        return MapToDto(site, employeeCount, vehicleCount);
    }

    public async Task<SiteDto> CreateSiteAsync(CreateSiteRequest request)
    {
        // Validate unique name
        if (await _context.Sites.AnyAsync(s => s.Name == request.Name))
            throw new Exception($"Site with name '{request.Name}' already exists");

        // Validate unique code if provided
        if (!string.IsNullOrEmpty(request.Code))
        {
            if (await _context.Sites.AnyAsync(s => s.Code == request.Code))
                throw new Exception($"Site with code '{request.Code}' already exists");
        }

        // Validate site manager if provided
        if (request.SiteManagerId.HasValue)
        {
            var manager = await _context.Users.FindAsync(request.SiteManagerId.Value);
            if (manager == null)
                throw new Exception("Site manager not found");
        }

        var site = new Site
        {
            Name = request.Name,
            Code = request.Code,
            Address = request.Address,
            City = request.City,
            PostalCode = request.PostalCode,
            Country = request.Country,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            SiteManagerId = request.SiteManagerId,
            Notes = request.Notes,
            IsActive = true
        };

        _context.Sites.Add(site);
        await _context.SaveChangesAsync();

        return (await GetSiteByIdAsync(site.Id))!;
    }

    public async Task<SiteDto> UpdateSiteAsync(int id, UpdateSiteRequest request)
    {
        var site = await _context.Sites.FindAsync(id);
        if (site == null)
            throw new Exception("Site not found");

        // Validate unique name if changed
        if (!string.IsNullOrEmpty(request.Name) && request.Name != site.Name)
        {
            if (await _context.Sites.AnyAsync(s => s.Name == request.Name && s.Id != id))
                throw new Exception($"Site with name '{request.Name}' already exists");
            site.Name = request.Name;
        }

        // Validate unique code if changed
        if (request.Code != null && request.Code != site.Code)
        {
            if (!string.IsNullOrEmpty(request.Code) && await _context.Sites.AnyAsync(s => s.Code == request.Code && s.Id != id))
                throw new Exception($"Site with code '{request.Code}' already exists");
            site.Code = request.Code;
        }

        if (request.Address != null)
            site.Address = request.Address;

        if (request.City != null)
            site.City = request.City;

        if (request.PostalCode != null)
            site.PostalCode = request.PostalCode;

        if (request.Country != null)
            site.Country = request.Country;

        if (request.Latitude.HasValue)
            site.Latitude = request.Latitude;

        if (request.Longitude.HasValue)
            site.Longitude = request.Longitude;

        if (request.SiteManagerId.HasValue)
        {
            var manager = await _context.Users.FindAsync(request.SiteManagerId.Value);
            if (manager == null)
                throw new Exception("Site manager not found");
            site.SiteManagerId = request.SiteManagerId;
        }

        if (request.IsActive.HasValue)
            site.IsActive = request.IsActive.Value;

        if (request.Notes != null)
            site.Notes = request.Notes;

        await _context.SaveChangesAsync();

        return (await GetSiteByIdAsync(id))!;
    }

    public async Task<bool> DeleteSiteAsync(int id)
    {
        var site = await _context.Sites.FindAsync(id);
        if (site == null)
            return false;

        // Check if site has active employees
        var hasEmployees = await _context.UserSites
            .AnyAsync(us => us.SiteId == id && us.EffectiveTo == null);

        if (hasEmployees)
            throw new Exception("Cannot delete site with active employees. Remove employees first.");

        // Check if site has vehicles
        var hasVehicles = await _context.Vehicles
            .AnyAsync(v => v.CurrentSiteId == id && v.IsActive);

        if (hasVehicles)
            throw new Exception("Cannot delete site with vehicles. Move vehicles first.");

        _context.Sites.Remove(site);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<UserDto>> GetSiteEmployeesAsync(int siteId)
    {
        var userSites = await _context.UserSites
            .Include(us => us.User)
            .ThenInclude(u => u.Department)
            .Where(us => us.SiteId == siteId && us.EffectiveTo == null)
            .ToListAsync();

        return userSites.Select(us => new UserDto
        {
            Id = us.User.Id,
            Username = us.User.Username,
            Email = us.User.Email,
            FirstName = us.User.FirstName,
            LastName = us.User.LastName,
            FullName = us.User.FullName,
            Role = us.User.Role,
            DepartmentId = us.User.DepartmentId,
            DepartmentName = us.User.Department?.Name,
            BadgeCode = us.User.BadgeCode,
            IsActive = us.User.IsActive
        }).ToList();
    }

    public async Task<List<VehicleDto>> GetSiteVehiclesAsync(int siteId)
    {
        var vehicles = await _context.Vehicles
            .Include(v => v.CurrentSite)
            .Where(v => v.CurrentSiteId == siteId)
            .ToListAsync();

        return vehicles.Select(v => new VehicleDto
        {
            Id = v.Id,
            LicensePlate = v.LicensePlate,
            VehicleType = v.VehicleType,
            Brand = v.Brand,
            Model = v.Model,
            Year = v.Year,
            Color = v.Color,
            CurrentSiteId = v.CurrentSiteId,
            CurrentSiteName = v.CurrentSite?.Name,
            Status = v.Status,
            Mileage = v.Mileage,
            LastMaintenanceDate = v.LastMaintenanceDate,
            NextMaintenanceDate = v.NextMaintenanceDate,
            Notes = v.Notes,
            IsActive = v.IsActive
        }).ToList();
    }

    private SiteDto MapToDto(Site site, int employeeCount, int vehicleCount)
    {
        return new SiteDto
        {
            Id = site.Id,
            Name = site.Name,
            Code = site.Code,
            Address = site.Address,
            City = site.City,
            PostalCode = site.PostalCode,
            Country = site.Country,
            Latitude = site.Latitude,
            Longitude = site.Longitude,
            SiteManagerId = site.SiteManagerId,
            SiteManagerName = site.SiteManager?.FullName,
            IsActive = site.IsActive,
            Notes = site.Notes,
            EmployeeCount = employeeCount,
            VehicleCount = vehicleCount
        };
    }
}
