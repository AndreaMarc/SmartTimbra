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

public class TimeEntriesControllerTests
{
    private TimeEntriesController CreateControllerWithUser(TimeEntryService service, User user)
    {
        var controller = new TimeEntriesController(service);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        controller.HttpContext.Items["User"] = user;
        return controller;
    }

    #region CreateTimeEntry Tests

    [Fact]
    public async Task CreateTimeEntry_ValidRequest_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Virtual",
            BadgeCode = user!.BadgeCode,
            DeviceInfo = "Test Device"
        };

        // Act
        var result = await controller.CreateTimeEntry(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var timeEntry = okResult!.Value as BadgeSystem.API.Models.DTOs.TimeEntryDto;
        timeEntry.Should().NotBeNull();
        timeEntry!.UserId.Should().Be(1);
    }

    [Fact]
    public async Task CreateTimeEntry_InvalidBadge_ReturnsBadRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Virtual",
            BadgeCode = "INVALID-BADGE"
        };

        // Act
        var result = await controller.CreateTimeEntry(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task CreateTimeEntry_DuplicateWithin60Seconds_ReturnsBadRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Virtual",
            BadgeCode = user!.BadgeCode
        };

        // Act - First entry
        await controller.CreateTimeEntry(request);
        // Act - Immediate duplicate
        var result = await controller.CreateTimeEntry(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region ScanBadge Tests

    [Fact]
    public async Task ScanBadge_ValidVirtualBadge_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        var request = new ScanBadgeRequest
        {
            BadgeCode = user!.BadgeCode,
            BadgeType = "Virtual",
            DeviceInfo = "Scanner"
        };

        // Act
        var result = await controller.ScanBadge(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var timeEntry = okResult!.Value as BadgeSystem.API.Models.DTOs.TimeEntryDto;
        timeEntry.Should().NotBeNull();
        timeEntry!.EntryType.Should().Be("Entry"); // First scan = Entry
    }

    [Fact]
    public async Task ScanBadge_ValidPhysicalBadge_ReturnsOk()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        var request = new ScanBadgeRequest
        {
            BadgeCode = "PHYS-BADGE-001",
            BadgeType = "Physical",
            DeviceInfo = "NFC Reader"
        };

        // Act
        var result = await controller.ScanBadge(request);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task ScanBadge_InvalidBadge_ReturnsBadRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        var request = new ScanBadgeRequest
        {
            BadgeCode = "INVALID-BADGE",
            BadgeType = "Virtual"
        };

        // Act
        var result = await controller.ScanBadge(request);

        // Assert
        result.Result.Should().BeOfType<BadRequestObjectResult>();
    }

    #endregion

    #region GetMyTimeEntries Tests

    [Fact]
    public async Task GetMyTimeEntries_ReturnsUserEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        // Create some entries
        context.TimeEntries.Add(new TimeEntry
        {
            UserId = 1,
            EntryType = "Entry",
            Timestamp = DateTime.UtcNow,
            BadgeType = "Virtual",
            BadgeCode = user!.BadgeCode
        });
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetMyTimeEntries(null, null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var entries = okResult!.Value as List<BadgeSystem.API.Models.DTOs.TimeEntryDto>;
        entries.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetMyTimeEntries_WithDateFilter_ReturnsFilteredEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        // Create entries with different dates
        context.TimeEntries.AddRange(
            new TimeEntry { UserId = 1, EntryType = "Entry", Timestamp = DateTime.UtcNow.AddDays(-10), BadgeType = "Virtual", BadgeCode = user!.BadgeCode },
            new TimeEntry { UserId = 1, EntryType = "Exit", Timestamp = DateTime.UtcNow, BadgeType = "Virtual", BadgeCode = user.BadgeCode }
        );
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetMyTimeEntries(DateTime.UtcNow.AddDays(-1), null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var entries = okResult!.Value as List<BadgeSystem.API.Models.DTOs.TimeEntryDto>;
        entries.Should().HaveCount(1);
        entries!.First().EntryType.Should().Be("Exit");
    }

    #endregion

    #region GetMyLastTimeEntry Tests

    [Fact]
    public async Task GetMyLastTimeEntry_WithEntries_ReturnsLatest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        context.TimeEntries.AddRange(
            new TimeEntry { UserId = 1, EntryType = "Entry", Timestamp = DateTime.UtcNow.AddHours(-2), BadgeType = "Virtual", BadgeCode = user!.BadgeCode },
            new TimeEntry { UserId = 1, EntryType = "Exit", Timestamp = DateTime.UtcNow, BadgeType = "Virtual", BadgeCode = user.BadgeCode }
        );
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetMyLastTimeEntry();

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var entry = okResult!.Value as BadgeSystem.API.Models.DTOs.TimeEntryDto;
        entry!.EntryType.Should().Be("Exit");
    }

    [Fact]
    public async Task GetMyLastTimeEntry_NoEntries_ReturnsNotFound()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        // Act
        var result = await controller.GetMyLastTimeEntry();

        // Assert
        result.Result.Should().BeOfType<NotFoundObjectResult>();
    }

    #endregion

    #region GetUserTimeEntries Tests

    [Fact]
    public async Task GetUserTimeEntries_AsAdmin_ReturnsUserEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var adminUser = await context.Users.FindAsync(1); // Admin
        var targetUser = await context.Users.FindAsync(2);
        var controller = CreateControllerWithUser(service, adminUser!);

        context.TimeEntries.Add(new TimeEntry
        {
            UserId = 2,
            EntryType = "Entry",
            Timestamp = DateTime.UtcNow,
            BadgeType = "Virtual",
            BadgeCode = targetUser!.BadgeCode
        });
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetUserTimeEntries(2, null, null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetUserTimeEntries_AsEmployee_OwnData_ReturnsEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        context.TimeEntries.Add(new TimeEntry
        {
            UserId = 3,
            EntryType = "Entry",
            Timestamp = DateTime.UtcNow,
            BadgeType = "Virtual",
            BadgeCode = empUser!.BadgeCode
        });
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetUserTimeEntries(3, null, null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetUserTimeEntries_AsEmployee_OtherData_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetUserTimeEntries(1, null, null));
    }

    #endregion

    #region GetAllTimeEntries Tests

    [Fact]
    public async Task GetAllTimeEntries_AsAdmin_ReturnsAllEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        var user1 = await context.Users.FindAsync(1);
        var user2 = await context.Users.FindAsync(2);

        context.TimeEntries.AddRange(
            new TimeEntry { UserId = 1, EntryType = "Entry", Timestamp = DateTime.UtcNow, BadgeType = "Virtual", BadgeCode = user1!.BadgeCode },
            new TimeEntry { UserId = 2, EntryType = "Entry", Timestamp = DateTime.UtcNow, BadgeType = "Virtual", BadgeCode = user2!.BadgeCode }
        );
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetAllTimeEntries(null, null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var entries = okResult!.Value as List<BadgeSystem.API.Models.DTOs.TimeEntryDto>;
        entries.Should().HaveCountGreaterThan(1);
    }

    [Fact]
    public async Task GetAllTimeEntries_AsEmployee_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetAllTimeEntries(null, null));
    }

    [Fact]
    public async Task GetAllTimeEntries_WithDateFilter_ReturnsFilteredEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        context.TimeEntries.AddRange(
            new TimeEntry { UserId = 1, EntryType = "Entry", Timestamp = DateTime.UtcNow.AddDays(-10), BadgeType = "Virtual", BadgeCode = adminUser!.BadgeCode },
            new TimeEntry { UserId = 1, EntryType = "Exit", Timestamp = DateTime.UtcNow, BadgeType = "Virtual", BadgeCode = adminUser.BadgeCode }
        );
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetAllTimeEntries(DateTime.UtcNow.AddDays(-1), null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var entries = okResult!.Value as List<BadgeSystem.API.Models.DTOs.TimeEntryDto>;
        entries.Should().HaveCount(1);
        entries!.First().EntryType.Should().Be("Exit");
    }

    #endregion

    #region GetMyWorkSessions Tests

    [Fact]
    public async Task GetMyWorkSessions_ReturnsUserSessions()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        context.WorkSessions.Add(new WorkSession
        {
            UserId = 1,
            Date = DateTime.UtcNow.Date,
            EntryTime = DateTime.UtcNow.AddHours(-4),
            ExitTime = DateTime.UtcNow,
            Duration = 240
        });
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetMyWorkSessions(null, null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var sessions = okResult!.Value as List<BadgeSystem.API.Models.DTOs.WorkSessionDto>;
        sessions.Should().NotBeEmpty();
    }

    [Fact]
    public async Task GetMyWorkSessions_WithDateFilter_ReturnsFilteredSessions()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, user!);

        context.WorkSessions.AddRange(
            new WorkSession { UserId = 1, Date = DateTime.UtcNow.Date.AddDays(-10), EntryTime = DateTime.UtcNow.AddDays(-10), Duration = 480 },
            new WorkSession { UserId = 1, Date = DateTime.UtcNow.Date, EntryTime = DateTime.UtcNow, Duration = 0 }
        );
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetMyWorkSessions(DateTime.UtcNow.Date.AddDays(-1), null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
        var okResult = result.Result as OkObjectResult;
        var sessions = okResult!.Value as List<BadgeSystem.API.Models.DTOs.WorkSessionDto>;
        sessions.Should().HaveCount(1);
        sessions!.First().Date.Should().Be(DateTime.UtcNow.Date);
    }

    #endregion

    #region GetUserWorkSessions Tests

    [Fact]
    public async Task GetUserWorkSessions_AsAdmin_ReturnsUserSessions()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var adminUser = await context.Users.FindAsync(1);
        var controller = CreateControllerWithUser(service, adminUser!);

        context.WorkSessions.Add(new WorkSession
        {
            UserId = 2,
            Date = DateTime.UtcNow.Date,
            EntryTime = DateTime.UtcNow.AddHours(-4),
            Duration = 240
        });
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetUserWorkSessions(2, null, null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetUserWorkSessions_AsEmployee_OwnData_ReturnsSessions()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        context.WorkSessions.Add(new WorkSession
        {
            UserId = 3,
            Date = DateTime.UtcNow.Date,
            EntryTime = DateTime.UtcNow.AddHours(-4),
            Duration = 240
        });
        await context.SaveChangesAsync();

        // Act
        var result = await controller.GetUserWorkSessions(3, null, null);

        // Assert
        result.Result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetUserWorkSessions_AsEmployee_OtherData_ThrowsUnauthorized()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var empUser = await context.Users.FindAsync(3);
        var controller = CreateControllerWithUser(service, empUser!);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            async () => await controller.GetUserWorkSessions(1, null, null));
    }

    #endregion
}
