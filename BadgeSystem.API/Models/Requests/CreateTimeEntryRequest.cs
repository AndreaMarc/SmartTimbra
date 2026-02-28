using System.ComponentModel.DataAnnotations;

namespace BadgeSystem.API.Models.Requests;

public class CreateTimeEntryRequest
{
    [Required]
    public string EntryType { get; set; } = string.Empty; // Entry, Exit

    [Required]
    public string BadgeType { get; set; } = string.Empty; // Virtual, Physical

    [Required]
    public string BadgeCode { get; set; } = string.Empty;

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public string? DeviceInfo { get; set; }
}
