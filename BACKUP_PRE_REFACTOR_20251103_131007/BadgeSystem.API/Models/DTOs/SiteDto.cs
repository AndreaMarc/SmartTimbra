namespace BadgeSystem.API.Models.DTOs;

public class SiteDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string Country { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? SiteManagerId { get; set; }
    public string? SiteManagerName { get; set; }
    public bool IsActive { get; set; }
    public string? Notes { get; set; }
    public int EmployeeCount { get; set; }
    public int VehicleCount { get; set; }
}

public class CreateSiteRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string Country { get; set; } = "Italia";
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? SiteManagerId { get; set; }
    public string? Notes { get; set; }
}

public class UpdateSiteRequest
{
    public string? Name { get; set; }
    public string? Code { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int? SiteManagerId { get; set; }
    public bool? IsActive { get; set; }
    public string? Notes { get; set; }
}
