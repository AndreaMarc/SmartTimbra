using System.ComponentModel.DataAnnotations;

namespace BadgeSystem.API.Models.Requests;

public class UpdateUserRequest
{
    [MaxLength(50)]
    public string? FirstName { get; set; }

    [MaxLength(50)]
    public string? LastName { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    public string? Role { get; set; }

    public int? DepartmentId { get; set; }

    public bool? IsActive { get; set; }

    [MinLength(6)]
    public string? Password { get; set; }
}
