using BadgeSystem.API.Controllers;
using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Services;
using BadgeSystem.API.Tests.Helpers;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BadgeSystem.API.Tests.Controllers;

public class LeaveControllerTests
{
    private readonly Mock<ILogger<LeaveService>> _mockServiceLogger;
    private readonly Mock<ILogger<LeaveController>> _mockControllerLogger;

    public LeaveControllerTests()
    {
        _mockServiceLogger = new Mock<ILogger<LeaveService>>();
        _mockControllerLogger = new Mock<ILogger<LeaveController>>();
    }

    private LeaveController CreateControllerWithUser(LeaveService service, User user)
    {
        var controller = new LeaveController(service, _mockControllerLogger.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controller.HttpContext.Items["User"] = user;
        return controller;
    }

    // ============ Leave Types Tests ============

    [Fact]
    public async Task GetAllLeaveTypes_ReturnsOkWithTypes()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var controller = new LeaveController(service, _mockControllerLogger.Object);

        var leaveType = new LeaveType { Name = "Vacation", IsActive = true, RequiresApproval = true, IsPaid = true, CountsTowardsBalance = true };
        context.LeaveTypes.Add(leaveType);
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetAllLeaveTypes(includeInactive: false);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
        var types = okResult!.Value as List<LeaveTypeDto>;
        types.Should().NotBeNull();
    }

    [Fact]
    public async Task GetLeaveTypeById_ValidId_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var controller = new LeaveController(service, _mockControllerLogger.Object);

        var leaveType = new LeaveType { Name = "Sick Leave", IsActive = true, RequiresApproval = false, IsPaid = true, CountsTowardsBalance = true };
        context.LeaveTypes.Add(leaveType);
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetLeaveTypeById(leaveType.Id);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetLeaveTypeById_InvalidId_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var controller = new LeaveController(service, _mockControllerLogger.Object);

        // Act
        var result = await controller.GetLeaveTypeById(999);

        // Assert
        result.Result.Should().BeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task CreateLeaveType_AsAdmin_ReturnsCreated()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var dto = new CreateLeaveTypeDto
        {
            Name = "Study Leave",
            Description = "Educational purposes",
            Color = "#0000FF",
            RequiresApproval = true,
            IsPaid = false,
            CountsTowardsBalance = false,
            RequiresAttachment = true,
            MaxDaysPerRequest = 10,
            MinDaysAdvanceNotice = 30,
            IsActive = true
        };

        // Act
        var result = await controller.CreateLeaveType(dto);

        // Assert
        var createdResult = result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
        createdResult!.StatusCode.Should().Be(201);
    }

    [Fact]
    public async Task CreateLeaveType_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var dto = new CreateLeaveTypeDto { Name = "Test", RequiresApproval = false, IsPaid = false, CountsTowardsBalance = false, IsActive = true };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.CreateLeaveType(dto));
    }

    [Fact]
    public async Task UpdateLeaveType_AsAdmin_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var leaveType = new LeaveType { Name = "Old Name", IsActive = true, RequiresApproval = false, IsPaid = false, CountsTowardsBalance = false };
        context.LeaveTypes.Add(leaveType);
        await context.SaveChangesAsync();

        var dto = new UpdateLeaveTypeDto { Name = "New Name", RequiresApproval = true, IsPaid = true, CountsTowardsBalance = true, IsActive = true };

        // Act
        var result = await controller.UpdateLeaveType(leaveType.Id, dto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task UpdateLeaveType_AsManager_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var managerUser = await context.Users.FindAsync(2);
        var controller = CreateControllerWithUser(service, managerUser!);

        var dto = new UpdateLeaveTypeDto { Name = "Test", RequiresApproval = false, IsPaid = false, CountsTowardsBalance = false, IsActive = true };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.UpdateLeaveType(1, dto));
    }

    // ============ Leave Balance Tests ============

    [Fact]
    public async Task GetAllLeaveBalances_AsAdmin_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.GetAllLeaveBalances();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllLeaveBalances_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetAllLeaveBalances());
    }

    [Fact]
    public async Task GetLeaveBalanceByUser_OwnBalance_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        // Act
        var result = await controller.GetLeaveBalanceByUser(1);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task CreateLeaveBalance_AsAdmin_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var dto = new CreateLeaveBalanceDto
        {
            UserId = 2,
            Year = 2024,
            VacationDaysTotal = 26,
            ROLHoursTotal = 104,
            PermitHoursTotal = 88
        };

        // Act
        var result = await controller.CreateLeaveBalance(dto);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
    }

    // ============ Leave Requests Tests ============

    [Fact]
    public async Task GetAllLeaveRequests_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var controller = new LeaveController(service, _mockControllerLogger.Object);

        // Act
        var result = await controller.GetAllLeaveRequests();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
    }

    [Fact]
    public async Task GetLeaveRequestById_ValidId_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var controller = new LeaveController(service, _mockControllerLogger.Object);

        var leaveType = new LeaveType { Name = "Test", IsActive = true, CountsTowardsBalance = false, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var request = new LeaveRequest
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow,
            TotalDays = 1,
            Status = "Pending"
        };
        context.LeaveRequests.Add(request);
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetLeaveRequestById(request.Id);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task CreateLeaveRequest_ValidDto_ReturnsCreated()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        var balance = new LeaveBalance { UserId = 1, Year = DateTime.UtcNow.Year, VacationDaysTotal = 26 };
        context.LeaveBalances.Add(balance);

        var leaveType = new LeaveType { Name = "Ferie", IsActive = true, CountsTowardsBalance = true, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);
        await context.SaveChangesAsync();

        var dto = new CreateLeaveRequestDto
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = DateTime.UtcNow.AddDays(10),
            EndDate = DateTime.UtcNow.AddDays(14),
            IsHalfDay = false,
            Reason = "Vacation"
        };

        // Act
        var result = await controller.CreateLeaveRequest(dto);

        // Assert
        var createdResult = result as CreatedAtActionResult;
        createdResult.Should().NotBeNull();
    }

    [Fact]
    public async Task ApproveLeaveRequest_AsManager_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var managerUser = await context.Users.FindAsync(2);
        var controller = CreateControllerWithUser(service, managerUser!);

        var balance = new LeaveBalance { UserId = 1, Year = DateTime.UtcNow.Year, VacationDaysPending = 5 };
        context.LeaveBalances.Add(balance);

        var leaveType = new LeaveType { Name = "Ferie", IsActive = true, CountsTowardsBalance = true, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var request = new LeaveRequest
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = DateTime.UtcNow.AddDays(10),
            EndDate = DateTime.UtcNow.AddDays(14),
            TotalDays = 5,
            TotalHours = 40,
            Status = "Pending"
        };
        context.LeaveRequests.Add(request);
        await context.SaveChangesAsync();

        var dto = new ApproveLeaveRequestDto { ManagerNotes = "Approved" };

        // Act
        var result = await controller.ApproveLeaveRequest(request.Id, dto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task ApproveLeaveRequest_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var dto = new ApproveLeaveRequestDto { ManagerNotes = "Test" };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.ApproveLeaveRequest(1, dto));
    }

    [Fact]
    public async Task RejectLeaveRequest_AsManager_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var managerUser = await context.Users.FindAsync(2);
        var controller = CreateControllerWithUser(service, managerUser!);

        var balance = new LeaveBalance { UserId = 1, Year = DateTime.UtcNow.Year, VacationDaysPending = 3 };
        context.LeaveBalances.Add(balance);

        var leaveType = new LeaveType { Name = "Ferie", IsActive = true, CountsTowardsBalance = true, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var request = new LeaveRequest
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = DateTime.UtcNow.AddDays(5),
            EndDate = DateTime.UtcNow.AddDays(7),
            TotalDays = 3,
            Status = "Pending"
        };
        context.LeaveRequests.Add(request);
        await context.SaveChangesAsync();

        var dto = new RejectLeaveRequestDto { RejectionReason = "Not enough coverage" };

        // Act
        var result = await controller.RejectLeaveRequest(request.Id, dto);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task RejectLeaveRequest_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var dto = new RejectLeaveRequestDto { RejectionReason = "Test" };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.RejectLeaveRequest(1, dto));
    }

    [Fact]
    public async Task CancelLeaveRequest_OwnRequest_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        var balance = new LeaveBalance { UserId = 1, Year = DateTime.UtcNow.Year, VacationDaysPending = 2 };
        context.LeaveBalances.Add(balance);

        var leaveType = new LeaveType { Name = "Ferie", IsActive = true, CountsTowardsBalance = true, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var request = new LeaveRequest
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = DateTime.UtcNow.AddDays(10),
            EndDate = DateTime.UtcNow.AddDays(11),
            TotalDays = 2,
            Status = "Pending"
        };
        context.LeaveRequests.Add(request);
        await context.SaveChangesAsync();

        // Act
        var result = await controller.CancelLeaveRequest(request.Id);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task DeleteLeaveRequest_AsAdmin_ReturnsNoContent()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var leaveType = new LeaveType { Name = "Test", IsActive = true, CountsTowardsBalance = false, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var request = new LeaveRequest
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow,
            TotalDays = 1,
            Status = "Pending"
        };
        context.LeaveRequests.Add(request);
        await context.SaveChangesAsync();

        // Act
        var result = await controller.DeleteLeaveRequest(request.Id);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeleteLeaveRequest_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.DeleteLeaveRequest(1));
    }

    // ============ Dashboard & Calendar Tests ============

    [Fact]
    public async Task GetDashboard_AsAdmin_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        // Act
        var result = await controller.GetDashboard();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
    }

    [Fact]
    public async Task GetDashboard_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetDashboard());
    }

    [Fact]
    public async Task GetCalendarEvents_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var controller = new LeaveController(service, _mockControllerLogger.Object);

        var startDate = DateTime.UtcNow;
        var endDate = DateTime.UtcNow.AddDays(30);

        // Act
        var result = await controller.GetCalendarEvents(startDate, endDate);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
    }

    // ============ Public Holidays Tests ============

    [Fact]
    public async Task GetPublicHolidays_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var controller = new LeaveController(service, _mockControllerLogger.Object);

        // Act
        var result = await controller.GetPublicHolidays();

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
    }

    [Fact]
    public async Task CreatePublicHoliday_AsAdmin_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var dto = new CreatePublicHolidayDto
        {
            Name = "Test Holiday",
            Date = new DateTime(2024, 12, 25),
            IsRecurring = true,
            IsNational = true
        };

        // Act
        var result = await controller.CreatePublicHoliday(dto);

        // Assert
        var okResult = result.Result as OkObjectResult;
        okResult.Should().NotBeNull();
    }

    [Fact]
    public async Task CreatePublicHoliday_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        var dto = new CreatePublicHolidayDto { Name = "Test", Date = DateTime.UtcNow, IsNational = false };

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.CreatePublicHoliday(dto));
    }

    [Fact]
    public async Task DeletePublicHoliday_AsAdmin_ReturnsNoContent()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var holiday = new PublicHoliday { Name = "Test", Date = DateTime.UtcNow, Year = DateTime.UtcNow.Year, IsNational = false };
        context.PublicHolidays.Add(holiday);
        await context.SaveChangesAsync();

        // Act
        var result = await controller.DeletePublicHoliday(holiday.Id);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task DeletePublicHoliday_AsManager_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockServiceLogger.Object);
        var managerUser = await context.Users.FindAsync(2);
        var controller = CreateControllerWithUser(service, managerUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.DeletePublicHoliday(1));
    }
}
