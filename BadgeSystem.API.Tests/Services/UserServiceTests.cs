using BadgeSystem.API.Services;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Tests.Helpers;
using FluentAssertions;
using Xunit;

namespace BadgeSystem.API.Tests.Services;

public class UserServiceTests
{
    #region GetAllUsersAsync Tests

    [Fact]
    public async Task GetAllUsersAsync_ReturnsAllActiveUsers()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.GetAllUsersAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3); // 3 active users seeded
        result.Should().AllSatisfy(u => u.IsActive.Should().BeTrue());
    }

    [Fact]
    public async Task GetAllUsersAsync_ExcludesInactiveUsers()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var user = await context.Users.FindAsync(1);
        user!.IsActive = false;
        await context.SaveChangesAsync();

        var service = new UserService(context);

        // Act
        var result = await service.GetAllUsersAsync();

        // Assert
        result.Should().HaveCount(2); // Only 2 active users
        result.Should().NotContain(u => u.Id == 1);
    }

    [Fact]
    public async Task GetAllUsersAsync_IncludesDepartmentName()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.GetAllUsersAsync();

        // Assert
        result.Should().AllSatisfy(u =>
        {
            u.DepartmentId.Should().NotBeNull();
            u.DepartmentName.Should().NotBeNullOrEmpty();
        });
    }

    #endregion

    #region GetUserByIdAsync Tests

    [Fact]
    public async Task GetUserByIdAsync_ValidId_ReturnsUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.GetUserByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Username.Should().Be("admin");
        result.DepartmentName.Should().Be("IT");
    }

    [Fact]
    public async Task GetUserByIdAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.GetUserByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetUserByIdAsync_InactiveUser_ReturnsUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var user = await context.Users.FindAsync(2);
        user!.IsActive = false;
        await context.SaveChangesAsync();

        var service = new UserService(context);

        // Act
        var result = await service.GetUserByIdAsync(2);

        // Assert
        result.Should().NotBeNull();
        result!.IsActive.Should().BeFalse();
    }

    #endregion

    #region CreateUserAsync Tests

    [Fact]
    public async Task CreateUserAsync_ValidRequest_CreatesUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new CreateUserRequest
        {
            Username = "newuser",
            Password = "Password123!",
            Email = "newuser@test.com",
            FirstName = "New",
            LastName = "User",
            Role = "Employee",
            DepartmentId = 1
        };

        // Act
        var result = await service.CreateUserAsync(request);

        // Assert
        result.Should().NotBeNull();
        result!.Username.Should().Be("newuser");
        result.Email.Should().Be("newuser@test.com");
        result.FirstName.Should().Be("New");
        result.LastName.Should().Be("User");
        result.Role.Should().Be("Employee");
        result.DepartmentId.Should().Be(1);
        result.BadgeCode.Should().NotBeNullOrEmpty();
        result.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task CreateUserAsync_DuplicateUsername_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new CreateUserRequest
        {
            Username = "admin", // Already exists
            Password = "Password123!",
            Email = "another@test.com",
            FirstName = "Another",
            LastName = "User",
            Role = "Employee"
        };

        // Act
        var result = await service.CreateUserAsync(request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateUserAsync_DuplicateEmail_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new CreateUserRequest
        {
            Username = "newuser",
            Password = "Password123!",
            Email = "admin@test.com", // Already exists
            FirstName = "Another",
            LastName = "User",
            Role = "Employee"
        };

        // Act
        var result = await service.CreateUserAsync(request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateUserAsync_HashesPassword()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new CreateUserRequest
        {
            Username = "testuser",
            Password = "PlainPassword123!",
            Email = "test@test.com",
            FirstName = "Test",
            LastName = "User",
            Role = "Employee"
        };

        // Act
        var result = await service.CreateUserAsync(request);

        // Assert
        result.Should().NotBeNull();
        var user = await context.Users.FindAsync(result!.Id);
        user!.PasswordHash.Should().NotBe("PlainPassword123!");
        user.PasswordHash.Should().StartWith("$2"); // BCrypt hash prefix
    }

    [Fact]
    public async Task CreateUserAsync_GeneratesBadgeCode()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new CreateUserRequest
        {
            Username = "testuser",
            Password = "Password123!",
            Email = "test@test.com",
            FirstName = "Test",
            LastName = "User",
            Role = "Employee"
        };

        // Act
        var result = await service.CreateUserAsync(request);

        // Assert
        result.Should().NotBeNull();
        result!.BadgeCode.Should().NotBeNullOrEmpty();
        result.BadgeCode.Should().StartWith("BADGE-"); // BadgeHelper generates BADGE-XXXXXXXX format
    }

    #endregion

    #region UpdateUserAsync Tests

    [Fact]
    public async Task UpdateUserAsync_ValidRequest_UpdatesUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new UpdateUserRequest
        {
            FirstName = "UpdatedFirst",
            LastName = "UpdatedLast",
            Email = "updated@test.com",
            Role = "Manager",
            DepartmentId = 2
        };

        // Act
        var result = await service.UpdateUserAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result!.FirstName.Should().Be("UpdatedFirst");
        result.LastName.Should().Be("UpdatedLast");
        result.Email.Should().Be("updated@test.com");
        result.Role.Should().Be("Manager");
        result.DepartmentId.Should().Be(2);
    }

    [Fact]
    public async Task UpdateUserAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new UpdateUserRequest
        {
            FirstName = "Updated"
        };

        // Act
        var result = await service.UpdateUserAsync(999, request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateUserAsync_DuplicateEmail_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new UpdateUserRequest
        {
            Email = "manager@test.com" // Already used by user ID 2
        };

        // Act
        var result = await service.UpdateUserAsync(1, request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateUserAsync_UpdatePassword_HashesPassword()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new UpdateUserRequest
        {
            Password = "NewPassword123!"
        };

        // Act
        var result = await service.UpdateUserAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        var user = await context.Users.FindAsync(1);
        user!.PasswordHash.Should().NotBe("NewPassword123!");
        user.PasswordHash.Should().StartWith("$2");
    }

    [Fact]
    public async Task UpdateUserAsync_UpdateIsActive_ChangesStatus()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        var request = new UpdateUserRequest
        {
            IsActive = false
        };

        // Act
        var result = await service.UpdateUserAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateUserAsync_PartialUpdate_PreservesOtherFields()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var originalUser = await service.GetUserByIdAsync(1);

        var request = new UpdateUserRequest
        {
            FirstName = "NewFirst"
            // Only updating FirstName
        };

        // Act
        var result = await service.UpdateUserAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result!.FirstName.Should().Be("NewFirst");
        result.LastName.Should().Be(originalUser!.LastName); // Preserved
        result.Email.Should().Be(originalUser.Email); // Preserved
        result.Role.Should().Be(originalUser.Role); // Preserved
    }

    #endregion

    #region DeleteUserAsync Tests

    [Fact]
    public async Task DeleteUserAsync_ValidId_SoftDeletesUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.DeleteUserAsync(1);

        // Assert
        result.Should().BeTrue();
        var user = await context.Users.FindAsync(1);
        user.Should().NotBeNull();
        user!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteUserAsync_InvalidId_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.DeleteUserAsync(999);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteUserAsync_AlreadyInactive_StillSucceeds()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var user = await context.Users.FindAsync(1);
        user!.IsActive = false;
        await context.SaveChangesAsync();

        var service = new UserService(context);

        // Act
        var result = await service.DeleteUserAsync(1);

        // Assert
        result.Should().BeTrue();
    }

    #endregion

    #region GetUserQRCodeAsync Tests

    [Fact]
    public async Task GetUserQRCodeAsync_ValidUserId_ReturnsQRCode()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.GetUserQRCodeAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetUserQRCodeAsync_InvalidUserId_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.GetUserQRCodeAsync(999);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region GetUsersByDepartmentAsync Tests

    [Fact]
    public async Task GetUsersByDepartmentAsync_ValidDepartment_ReturnsUsers()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var result = await service.GetUsersByDepartmentAsync(1); // IT department

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1); // Only admin is in IT
        result.First().DepartmentId.Should().Be(1);
        result.First().DepartmentName.Should().Be("IT");
    }

    [Fact]
    public async Task GetUsersByDepartmentAsync_EmptyDepartment_ReturnsEmptyList()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();

        // Add department without users
        var emptyDept = new Department { Id = 99, Name = "Empty", Description = "Empty Dept" };
        context.Departments.Add(emptyDept);
        await context.SaveChangesAsync();

        var service = new UserService(context);

        // Act
        var result = await service.GetUsersByDepartmentAsync(99);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetUsersByDepartmentAsync_ExcludesInactiveUsers()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var user = await context.Users.FindAsync(1); // Admin in IT department
        user!.IsActive = false;
        await context.SaveChangesAsync();

        var service = new UserService(context);

        // Act
        var result = await service.GetUsersByDepartmentAsync(1);

        // Assert
        result.Should().BeEmpty(); // No active users in IT after deactivating admin
    }

    [Fact]
    public async Task GetUsersByDepartmentAsync_MultipleDepartments_ReturnsOnlyMatchingDepartment()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);

        // Act
        var itUsers = await service.GetUsersByDepartmentAsync(1);
        var hrUsers = await service.GetUsersByDepartmentAsync(2);
        var salesUsers = await service.GetUsersByDepartmentAsync(3);

        // Assert
        itUsers.Should().HaveCount(1); // Admin
        hrUsers.Should().HaveCount(1); // Manager
        salesUsers.Should().HaveCount(1); // Employee
    }

    #endregion
}
