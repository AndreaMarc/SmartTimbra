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

public class DepartmentsControllerTests
{
    private DepartmentsController CreateControllerWithUser(DepartmentService service, User user)
    {
        var controller = new DepartmentsController(service);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controller.HttpContext.Items["User"] = user;
        return controller;
    }

    [Fact]
    public async Task GetAllDepartments_ReturnsOkWithDepartments()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.GetAllDepartments();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var departments = okResult.Value as List<BadgeSystem.API.Models.DTOs.DepartmentDto>;
        departments.Should().NotBeNull();
        departments!.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetAllDepartments_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateInMemoryDbContext();
        var service = new DepartmentService(context);
        var controller = new DepartmentsController(service);

        // Act
        var result = await controller.GetAllDepartments();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        var departments = okResult!.Value as List<BadgeSystem.API.Models.DTOs.DepartmentDto>;
        departments.Should().NotBeNull();
        departments!.Should().BeEmpty();
    }

    [Fact]
    public async Task GetDepartmentById_ValidId_ReturnsOkWithDepartment()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var controller = new DepartmentsController(service);

        // Act
        var result = await controller.GetDepartmentById(1);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var department = okResult.Value as BadgeSystem.API.Models.DTOs.DepartmentDto;
        department.Should().NotBeNull();
        department!.Id.Should().Be(1);
        department.Name.Should().Be("IT");
    }

    [Fact]
    public async Task GetDepartmentById_InvalidId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var controller = new DepartmentsController(service);

        // Act
        var result = await controller.GetDepartmentById(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
        var notFoundResult = result.Result as NotFoundObjectResult;
        notFoundResult!.StatusCode.Should().Be(404);
    }

    [Fact]
    public async Task CreateDepartment_AsAdmin_ReturnsCreatedResult()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "Marketing",
            Description = "Marketing Department"
        };

        // Act
        var result = await controller.CreateDepartment(request);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        createdResult!.StatusCode.Should().Be(201);
        var department = createdResult.Value as BadgeSystem.API.Models.DTOs.DepartmentDto;
        department.Should().NotBeNull();
        department!.Name.Should().Be("Marketing");
    }

    [Fact]
    public async Task CreateDepartment_AsManager_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var managerUser = await context.Users.FindAsync(2);
        var controller = CreateControllerWithUser(service, managerUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "Finance",
            Description = "Finance Department"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.CreateDepartment(request));
    }

    [Fact]
    public async Task CreateDepartment_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "Legal",
            Description = "Legal Department"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.CreateDepartment(request));
    }

    [Fact]
    public async Task CreateDepartment_ReturnsCreatedAtAction()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "Operations",
            Description = "Operations Department"
        };

        // Act
        var result = await controller.CreateDepartment(request);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        createdResult!.ActionName.Should().Be(nameof(DepartmentsController.GetDepartmentById));
        createdResult.RouteValues.Should().ContainKey("id");
    }

    [Fact]
    public async Task UpdateDepartment_AsAdmin_ValidId_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "IT Updated",
            Description = "Updated IT Department"
        };

        // Act
        var result = await controller.UpdateDepartment(1, request);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult!.StatusCode.Should().Be(200);
        var department = okResult.Value as BadgeSystem.API.Models.DTOs.DepartmentDto;
        department.Should().NotBeNull();
        department!.Name.Should().Be("IT Updated");
    }

    [Fact]
    public async Task UpdateDepartment_AsAdmin_InvalidId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "Test",
            Description = "Test"
        };

        // Act
        var result = await controller.UpdateDepartment(999, request);

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task UpdateDepartment_AsManager_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var managerUser = await context.Users.FindAsync(2);
        var controller = CreateControllerWithUser(service, managerUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "HR Updated",
            Description = "Updated"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.UpdateDepartment(2, request));
    }

    [Fact]
    public async Task UpdateDepartment_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "Sales Updated",
            Description = "Updated"
        };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.UpdateDepartment(3, request));
    }

    [Fact]
    public async Task DeleteDepartment_AsAdmin_ValidId_ReturnsNoContent()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.DeleteDepartment(1);

        // Assert
        result.Should().BeOfType<NoContentResult>();
        var noContentResult = result as NoContentResult;
        noContentResult!.StatusCode.Should().Be(204);
    }

    [Fact]
    public async Task DeleteDepartment_AsAdmin_InvalidId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.DeleteDepartment(999);

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task DeleteDepartment_AsManager_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var managerUser = await context.Users.FindAsync(2);
        var controller = CreateControllerWithUser(service, managerUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.DeleteDepartment(2));
    }

    [Fact]
    public async Task DeleteDepartment_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.DeleteDepartment(3));
    }

    [Fact]
    public async Task GetAllDepartments_ReturnsListWithCorrectDtoStructure()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var controller = new DepartmentsController(service);

        // Act
        var result = await controller.GetAllDepartments();

        // Assert
        var okResult = result.Result as OkObjectResult;
        var departments = okResult!.Value as List<BadgeSystem.API.Models.DTOs.DepartmentDto>;
        departments!.First().Should().Match<BadgeSystem.API.Models.DTOs.DepartmentDto>(d =>
            d.Id > 0 &&
            !string.IsNullOrEmpty(d.Name) &&
            d.EmployeeCount >= 0);
    }

    [Fact]
    public async Task CreateDepartment_WithManager_AssignsManagerCorrectly()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "Research",
            Description = "Research Department",
            ManagerId = 2
        };

        // Act
        var result = await controller.CreateDepartment(request);

        // Assert
        var createdResult = result.Result as CreatedAtActionResult;
        var department = createdResult!.Value as BadgeSystem.API.Models.DTOs.DepartmentDto;
        department.Should().NotBeNull();
        department!.ManagerId.Should().Be(2);
    }

    [Fact]
    public async Task UpdateDepartment_ChangesPersistedCorrectly()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var request = new CreateDepartmentRequest
        {
            Name = "IT Modified",
            Description = "Modified Description",
            ManagerId = 1
        };

        // Act
        await controller.UpdateDepartment(1, request);
        var getResult = await controller.GetDepartmentById(1);

        // Assert
        var okResult = getResult.Result as OkObjectResult;
        var department = okResult!.Value as BadgeSystem.API.Models.DTOs.DepartmentDto;
        department.Should().NotBeNull();
        department!.Name.Should().Be("IT Modified");
        department.Description.Should().Be("Modified Description");
    }
}
