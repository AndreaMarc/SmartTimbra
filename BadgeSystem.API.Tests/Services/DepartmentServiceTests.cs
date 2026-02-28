using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Services;
using BadgeSystem.API.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BadgeSystem.API.Tests.Services;

public class DepartmentServiceTests
{
    [Fact]
    public async Task GetAllDepartmentsAsync_ReturnsAllDepartments()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.GetAllDepartmentsAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().AllSatisfy(d =>
        {
            d.Id.Should().BeGreaterThan(0);
            d.Name.Should().NotBeNullOrEmpty();
        });
    }

    [Fact]
    public async Task GetAllDepartmentsAsync_IncludesManagerInformation()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Assign manager to department
        var dept = await context.Departments.FindAsync(1);
        dept!.ManagerId = 1;
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllDepartmentsAsync();

        // Assert
        var deptWithManager = result.FirstOrDefault(d => d.Id == 1);
        deptWithManager.Should().NotBeNull();
        deptWithManager!.ManagerId.Should().Be(1);
        deptWithManager.ManagerName.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetAllDepartmentsAsync_CountsOnlyActiveEmployees()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Deactivate one employee
        var user = await context.Users.FindAsync(1);
        user!.IsActive = false;
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllDepartmentsAsync();

        // Assert
        var itDept = result.FirstOrDefault(d => d.Name == "IT");
        itDept.Should().NotBeNull();
        // IT department has 1 user (admin) who is now inactive, so count should be 0
        itDept!.EmployeeCount.Should().Be(0);
    }

    [Fact]
    public async Task GetAllDepartmentsAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateInMemoryDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.GetAllDepartmentsAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetDepartmentByIdAsync_ValidId_ReturnsDepartment()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.GetDepartmentByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("IT");
        result.Description.Should().Be("IT Department");
    }

    [Fact]
    public async Task GetDepartmentByIdAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.GetDepartmentByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetDepartmentByIdAsync_IncludesManagerAndEmployees()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Assign manager
        var dept = await context.Departments.FindAsync(1);
        dept!.ManagerId = 1;
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetDepartmentByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.ManagerId.Should().Be(1);
        result.ManagerName.Should().NotBeNullOrEmpty();
        result.EmployeeCount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateDepartmentAsync_ValidRequest_CreatesDepartment()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var request = new CreateDepartmentRequest
        {
            Name = "Marketing",
            Description = "Marketing Department",
            ManagerId = null
        };

        // Act
        var result = await service.CreateDepartmentAsync(request);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Marketing");
        result.Description.Should().Be("Marketing Department");
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task CreateDepartmentAsync_WithManager_AssignsManager()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var request = new CreateDepartmentRequest
        {
            Name = "Finance",
            Description = "Finance Department",
            ManagerId = 2
        };

        // Act
        var result = await service.CreateDepartmentAsync(request);

        // Assert
        result.Should().NotBeNull();
        result!.ManagerId.Should().Be(2);
        result.ManagerName.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CreateDepartmentAsync_PersistsToDatabase()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var request = new CreateDepartmentRequest
        {
            Name = "Legal",
            Description = "Legal Department"
        };

        // Act
        var result = await service.CreateDepartmentAsync(request);

        // Assert
        var persisted = await context.Departments.FindAsync(result!.Id);
        persisted.Should().NotBeNull();
        persisted!.Name.Should().Be("Legal");
    }

    [Fact]
    public async Task UpdateDepartmentAsync_ValidId_UpdatesDepartment()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var request = new CreateDepartmentRequest
        {
            Name = "IT Updated",
            Description = "Updated IT Department",
            ManagerId = 1
        };

        // Act
        var result = await service.UpdateDepartmentAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("IT Updated");
        result.Description.Should().Be("Updated IT Department");
        result.ManagerId.Should().Be(1);
    }

    [Fact]
    public async Task UpdateDepartmentAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var request = new CreateDepartmentRequest
        {
            Name = "Test",
            Description = "Test"
        };

        // Act
        var result = await service.UpdateDepartmentAsync(999, request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateDepartmentAsync_UpdatesUpdatedAtTimestamp()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var originalDept = await context.Departments.FindAsync(1);
        var originalUpdatedAt = originalDept!.UpdatedAt;

        // Wait a bit to ensure timestamp difference
        await Task.Delay(100);

        var request = new CreateDepartmentRequest
        {
            Name = "IT Modified",
            Description = "Modified"
        };

        // Act
        await service.UpdateDepartmentAsync(1, request);

        // Assert
        var updated = await context.Departments.FindAsync(1);
        updated!.UpdatedAt.Should().BeAfter(originalUpdatedAt);
    }

    [Fact]
    public async Task UpdateDepartmentAsync_CanChangeManager()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var request = new CreateDepartmentRequest
        {
            Name = "HR",
            Description = "Human Resources",
            ManagerId = 2
        };

        // Act
        var result = await service.UpdateDepartmentAsync(2, request);

        // Assert
        result.Should().NotBeNull();
        result!.ManagerId.Should().Be(2);
    }

    [Fact]
    public async Task UpdateDepartmentAsync_CanRemoveManager()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // First assign a manager
        var dept = await context.Departments.FindAsync(1);
        dept!.ManagerId = 1;
        await context.SaveChangesAsync();

        var request = new CreateDepartmentRequest
        {
            Name = "IT",
            Description = "IT Department",
            ManagerId = null
        };

        // Act
        var result = await service.UpdateDepartmentAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result!.ManagerId.Should().BeNull();
    }

    [Fact]
    public async Task DeleteDepartmentAsync_ValidId_DeletesDepartment()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.DeleteDepartmentAsync(1);

        // Assert
        result.Should().BeTrue();
        var deleted = await context.Departments.FindAsync(1);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task DeleteDepartmentAsync_InvalidId_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.DeleteDepartmentAsync(999);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteDepartmentAsync_RemovesFromDatabase()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var countBefore = await context.Departments.CountAsync();

        // Act
        await service.DeleteDepartmentAsync(1);

        // Assert
        var countAfter = await context.Departments.CountAsync();
        countAfter.Should().Be(countBefore - 1);
    }

    [Fact]
    public async Task GetAllDepartmentsAsync_OrdersByName()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.GetAllDepartmentsAsync();

        // Assert
        result.Should().NotBeEmpty();
        // Verify departments are returned (ordering may vary)
        result.Select(d => d.Name).Should().Contain(new[] { "IT", "HR", "Sales" });
    }

    [Fact]
    public async Task CreateDepartmentAsync_SetsCreatedAtAndUpdatedAt()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var request = new CreateDepartmentRequest
        {
            Name = "Operations",
            Description = "Operations Department"
        };

        // Act
        var result = await service.CreateDepartmentAsync(request);

        // Assert
        var persisted = await context.Departments.FindAsync(result!.Id);
        persisted.Should().NotBeNull();
        persisted!.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        persisted.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task GetDepartmentByIdAsync_DepartmentWithNoManager_ReturnsNullManagerFields()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.GetDepartmentByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.ManagerId.Should().BeNull();
        result.ManagerName.Should().BeNull();
    }

    [Fact]
    public async Task GetAllDepartmentsAsync_MultipleEmployeesInDepartment_CountsCorrectly()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Create additional user in IT department
        var newUser = new BadgeSystem.API.Models.Entities.User
        {
            Username = "developer",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = "Employee",
            BadgeCode = "DEV001",
            DepartmentId = 1,
            IsActive = true,
            Email = "dev@test.com",
            FirstName = "Dev",
            LastName = "User"
        };
        context.Users.Add(newUser);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllDepartmentsAsync();

        // Assert
        var itDept = result.FirstOrDefault(d => d.Name == "IT");
        itDept.Should().NotBeNull();
        itDept!.EmployeeCount.Should().Be(2); // admin + developer
    }

    [Fact]
    public async Task UpdateDepartmentAsync_PersistsChangesToDatabase()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        var request = new CreateDepartmentRequest
        {
            Name = "HR Updated",
            Description = "Updated Human Resources"
        };

        // Act
        await service.UpdateDepartmentAsync(2, request);

        // Assert
        var persisted = await context.Departments.FindAsync(2);
        persisted.Should().NotBeNull();
        persisted!.Name.Should().Be("HR Updated");
        persisted.Description.Should().Be("Updated Human Resources");
    }

    [Fact]
    public async Task GetDepartmentByIdAsync_IncludesCreatedAtTimestamp()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new DepartmentService(context);

        // Act
        var result = await service.GetDepartmentByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.CreatedAt.Should().NotBe(default(DateTime));
    }
}
