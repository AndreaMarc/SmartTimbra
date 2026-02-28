using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;

namespace BadgeSystem.API.Extensions;

/// <summary>
/// Extension methods for User entity to DTO mapping
/// Centralizes mapping logic to reduce code duplication
/// </summary>
public static class UserMappingExtensions
{
    /// <summary>
    /// Maps User entity to UserDto
    /// </summary>
    public static UserDto ToDto(this User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            BadgeCode = user.BadgeCode,
            Role = user.Role,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            HasCompletedSizeForm = user.HasCompletedSizeForm,
            SizeFormCompletedAt = user.SizeFormCompletedAt
        };
    }

    /// <summary>
    /// Maps collection of User entities to DTOs
    /// </summary>
    public static List<UserDto> ToDtoList(this IEnumerable<User> users)
    {
        return users.Select(u => u.ToDto()).ToList();
    }
}
