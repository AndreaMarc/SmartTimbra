using BadgeSystem.API.Controllers;
using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using BadgeSystem.API.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace BadgeSystem.API.Tests.Controllers;

public class UsersControllerTests
{
    private UsersController CreateControllerWithUser(UserService service, User user)
    {
        var controller = new UsersController(service);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controller.HttpContext.Items["User"] = user;
        return controller;
    }

    #region GetAllUsers Tests

    [Fact]
    public async Task GetAllUsers_AsAdmin_ReturnsAllUsers()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1); // Admin
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.GetAllUsers();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var users = okResult!.Value as List<BadgeSystem.API.Models.DTOs.UserDto>;
        users.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetAllUsers_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3); // Employee
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetAllUsers());
    }

    #endregion

    #region GetUserById Tests

    [Fact]
    public async Task GetUserById_AsAdmin_ReturnsUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.GetUserById(2);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var user = okResult!.Value as BadgeSystem.API.Models.DTOs.UserDto;
        user!.Id.Should().Be(2);
    }

    [Fact]
    public async Task GetUserById_AsEmployee_OwnData_ReturnsUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act
        var result = await controller.GetUserById(3); // Own ID

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetUserById_AsEmployee_OtherData_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetUserById(1)); // Other user ID
    }

    [Fact]
    public async Task GetUserById_InvalidId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.GetUserById(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region CreateUser Tests

    [Fact]
    public async Task CreateUser_AsAdmin_CreatesUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new CreateUserRequest
        {
            Username = "newuser",
            Password = "Password123!",
            Email = "new@test.com",
            FirstName = "New",
            LastName = "User",
            Role = "Employee",
            DepartmentId = 1
        };

        // Act
        var result = await controller.CreateUser(request);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result.Result as CreatedAtActionResult;
        var user = createdResult!.Value as BadgeSystem.API.Models.DTOs.UserDto;
        user!.Username.Should().Be("newuser");
    }

    [Fact]
    public async Task CreateUser_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var request = new CreateUserRequest
        {
            Username = "newuser",
            Password = "Password123!",
            Email = "new@test.com",
            FirstName = "New",
            LastName = "User",
            Role = "Employee"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.CreateUser(request));
    }

    [Fact]
    public async Task CreateUser_DuplicateUsername_ReturnsBadRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new CreateUserRequest
        {
            Username = "admin", // Duplicate
            Password = "Password123!",
            Email = "new@test.com",
            FirstName = "New",
            LastName = "User",
            Role = "Employee"
        };

        // Act
        var result = await controller.CreateUser(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region UpdateUser Tests

    [Fact]
    public async Task UpdateUser_AsAdmin_UpdatesUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new UpdateUserRequest
        {
            FirstName = "Updated",
            Role = "Manager" // Admin can change role
        };

        // Act
        var result = await controller.UpdateUser(2, request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var user = okResult!.Value as BadgeSystem.API.Models.DTOs.UserDto;
        user!.FirstName.Should().Be("Updated");
        user.Role.Should().Be("Manager");
    }

    [Fact]
    public async Task UpdateUser_AsEmployee_OwnData_WithoutRoleChange_UpdatesUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var request = new UpdateUserRequest
        {
            FirstName = "Updated"
            // No role change
        };

        // Act
        var result = await controller.UpdateUser(3, request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task UpdateUser_AsEmployee_TryingToChangeRole_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var request = new UpdateUserRequest
        {
            Role = "Admin" // Trying to elevate privileges
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.UpdateUser(3, request));
    }

    [Fact]
    public async Task UpdateUser_AsEmployee_OtherData_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var request = new UpdateUserRequest
        {
            FirstName = "Hacked"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.UpdateUser(1, request)); // Different user
    }

    [Fact]
    public async Task UpdateUser_InvalidId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new UpdateUserRequest
        {
            FirstName = "Updated"
        };

        // Act
        var result = await controller.UpdateUser(999, request);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region DeleteUser Tests

    [Fact]
    public async Task DeleteUser_AsAdmin_DeletesUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.DeleteUser(2);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        var user = await context.Users.FindAsync(2);
        user!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteUser_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.DeleteUser(2));
    }

    [Fact]
    public async Task DeleteUser_InvalidId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.DeleteUser(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region GetUserQRCode Tests

    [Fact]
    public async Task GetUserQRCode_AsEmployee_OwnQRCode_ReturnsImage()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act
        var result = await controller.GetUserQRCode(3);

        // Assert
        result.Should().BeOfType<FileContentResult>();
        var fileResult = result as FileContentResult;
        fileResult!.ContentType.Should().Be("image/png");
        fileResult.FileContents.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetUserQRCode_AsEmployee_OtherQRCode_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetUserQRCode(1));
    }

    [Fact]
    public async Task GetUserQRCode_InvalidId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.GetUserQRCode(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region GetUsersByDepartment Tests

    [Fact]
    public async Task GetUsersByDepartment_AsAdmin_ReturnsUsers()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.GetUsersByDepartment(1);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var users = okResult!.Value as List<BadgeSystem.API.Models.DTOs.UserDto>;
        users.Should().HaveCount(1); // Only admin in IT dept
    }

    [Fact]
    public async Task GetUsersByDepartment_AsManager_OwnDepartment_ReturnsUsers()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var managerUser = await context.Users.FindAsync(2); // Manager in HR (dept 2)
        var controller = CreateControllerWithUser(service, managerUser!);

        // Act
        var result = await controller.GetUsersByDepartment(2);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetUsersByDepartment_AsManager_OtherDepartment_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var managerUser = await context.Users.FindAsync(2); // Manager in HR (dept 2)
        var controller = CreateControllerWithUser(service, managerUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetUsersByDepartment(1)); // Different dept
    }

    [Fact]
    public async Task GetUsersByDepartment_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new UserService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetUsersByDepartment(1));
    }

    #endregion
}
