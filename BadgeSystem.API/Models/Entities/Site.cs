namespace BadgeSystem.API.Models.Entities;

public class Site
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string Country { get; set; } = "Italia";
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? SiteManagerId { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User? SiteManager { get; set; }
    public ICollection<UserSite> UserSites { get; set; } = new List<UserSite>();
    public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    public ICollection<EmployeeGroup> EmployeeGroups { get; set; } = new List<EmployeeGroup>();
}
