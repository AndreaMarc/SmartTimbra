using BadgeSystem.API.Services;
using BadgeSystem.API.Models.Requests;
using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BadgeSystem.API.Tests.Services;

public class TimeEntryServiceTests
{
    #region CreateTimeEntryAsync Tests

    [Fact]
    public async Task CreateTimeEntryAsync_ValidVirtualBadge_CreatesEntry()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Virtual",
            BadgeCode = user!.BadgeCode,
            DeviceInfo = "Test Device"
        };

        // Act
        var result = await service.CreateTimeEntryAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(1);
        result.EntryType.Should().Be("Entry");
        result.BadgeType.Should().Be("Virtual");
    }

    [Fact]
    public async Task CreateTimeEntryAsync_ValidPhysicalBadge_CreatesEntry()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Physical",
            BadgeCode = "PHYS-BADGE-001",
            DeviceInfo = "Scanner"
        };

        // Act
        var result = await service.CreateTimeEntryAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        result!.BadgeType.Should().Be("Physical");
        result.BadgeCode.Should().Be("PHYS-BADGE-001");
    }

    [Fact]
    public async Task CreateTimeEntryAsync_InvalidUser_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Virtual",
            BadgeCode = "ANY-BADGE"
        };

        // Act
        var result = await service.CreateTimeEntryAsync(999, request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateTimeEntryAsync_InvalidBadgeCode_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Virtual",
            BadgeCode = "WRONG-BADGE"
        };

        // Act
        var result = await service.CreateTimeEntryAsync(1, request);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateTimeEntryAsync_DuplicateWithin60Seconds_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Virtual",
            BadgeCode = user!.BadgeCode
        };

        // Act - First entry
        var first = await service.CreateTimeEntryAsync(1, request);
        // Act - Immediate duplicate
        var duplicate = await service.CreateTimeEntryAsync(1, request);

        // Assert
        first.Should().NotBeNull();
        duplicate.Should().BeNull(); // Blocked by 60-second rule
    }

    [Fact]
    public async Task CreateTimeEntryAsync_Entry_CreatesWorkSession()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);

        var request = new CreateTimeEntryRequest
        {
            EntryType = "Entry",
            BadgeType = "Virtual",
            BadgeCode = user!.BadgeCode
        };

        // Act
        var result = await service.CreateTimeEntryAsync(1, request);

        // Assert
        result.Should().NotBeNull();
        var session = await context.WorkSessions
            .FirstOrDefaultAsync(ws => ws.UserId == 1 && ws.ExitTime == null);
        session.Should().NotBeNull();
        session!.IsOpen.Should().BeTrue();
    }

    #endregion

    #region GetUserTimeEntriesAsync Tests

    [Fact]
    public async Task GetUserTimeEntriesAsync_NoFilters_ReturnsAllEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        // Create test entries
        var user = await context.Users.FindAsync(1);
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
        var result = await service.GetUserTimeEntriesAsync(1);

        // Assert
        result.Should().NotBeEmpty();
        result.Should().AllSatisfy(e => e.UserId.Should().Be(1));
    }

    [Fact]
    public async Task GetUserTimeEntriesAsync_WithDateFilter_ReturnsFilteredEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);

        // Add entries with different dates
        context.TimeEntries.Add(new TimeEntry
        {
            UserId = 1,
            EntryType = "Entry",
            Timestamp = DateTime.UtcNow.AddDays(-5),
            BadgeType = "Virtual",
            BadgeCode = user!.BadgeCode
        });
        context.TimeEntries.Add(new TimeEntry
        {
            UserId = 1,
            EntryType = "Exit",
            Timestamp = DateTime.UtcNow,
            BadgeType = "Virtual",
            BadgeCode = user.BadgeCode
        });
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetUserTimeEntriesAsync(1, DateTime.UtcNow.AddDays(-1));

        // Assert
        result.Should().HaveCount(1);
        result.First().EntryType.Should().Be("Exit");
    }

    #endregion

    #region GetAllTimeEntriesAsync Tests

    [Fact]
    public async Task GetAllTimeEntriesAsync_ReturnsAllUsersEntries()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        // Add entries for different users
        var user1 = await context.Users.FindAsync(1);
        var user2 = await context.Users.FindAsync(2);

        context.TimeEntries.AddRange(
            new TimeEntry { UserId = 1, EntryType = "Entry", Timestamp = DateTime.UtcNow, BadgeType = "Virtual", BadgeCode = user1!.BadgeCode },
            new TimeEntry { UserId = 2, EntryType = "Entry", Timestamp = DateTime.UtcNow, BadgeType = "Virtual", BadgeCode = user2!.BadgeCode }
        );
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllTimeEntriesAsync();

        // Assert
        result.Should().HaveCountGreaterThan(1);
    }

    #endregion

    #region GetLastTimeEntryAsync Tests

    [Fact]
    public async Task GetLastTimeEntryAsync_ReturnsLatestEntry()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);

        context.TimeEntries.AddRange(
            new TimeEntry { UserId = 1, EntryType = "Entry", Timestamp = DateTime.UtcNow.AddHours(-2), BadgeType = "Virtual", BadgeCode = user!.BadgeCode },
            new TimeEntry { UserId = 1, EntryType = "Exit", Timestamp = DateTime.UtcNow, BadgeType = "Virtual", BadgeCode = user.BadgeCode }
        );
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetLastTimeEntryAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.EntryType.Should().Be("Exit");
    }

    [Fact]
    public async Task GetLastTimeEntryAsync_NoEntries_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        // Act
        var result = await service.GetLastTimeEntryAsync(1);

        // Assert
        result.Should().BeNull();
    }

    #endregion

    #region GetUserWorkSessionsAsync Tests

    [Fact]
    public async Task GetUserWorkSessionsAsync_ReturnsUserSessions()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        context.WorkSessions.Add(new WorkSession
        {
            UserId = 1,
            Date = DateTime.UtcNow.Date,
            EntryTime = DateTime.UtcNow.AddHours(-8),
            ExitTime = DateTime.UtcNow.AddHours(-4),
            Duration = 240
        });
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetUserWorkSessionsAsync(1);

        // Assert
        result.Should().NotBeEmpty();
        result.First().UserId.Should().Be(1);
    }

    [Fact]
    public async Task GetUserWorkSessionsAsync_WithDateFilter_ReturnsFilteredSessions()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        context.WorkSessions.AddRange(
            new WorkSession { UserId = 1, Date = DateTime.UtcNow.Date.AddDays(-10), EntryTime = DateTime.UtcNow.AddDays(-10), Duration = 480 },
            new WorkSession { UserId = 1, Date = DateTime.UtcNow.Date, EntryTime = DateTime.UtcNow, Duration = 0 }
        );
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetUserWorkSessionsAsync(1, DateTime.UtcNow.Date.AddDays(-1));

        // Assert
        result.Should().HaveCount(1);
        result.First().Date.Should().Be(DateTime.UtcNow.Date);
    }

    #endregion

    #region ScanAndCreateTimeEntryAsync Tests

    [Fact]
    public async Task ScanAndCreateTimeEntryAsync_ValidVirtualBadge_CreatesEntry()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);

        // Act
        var result = await service.ScanAndCreateTimeEntryAsync(user!.BadgeCode, "Virtual", "Scanner");

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(1);
        result.EntryType.Should().Be("Entry"); // First scan = Entry
    }

    [Fact]
    public async Task ScanAndCreateTimeEntryAsync_ValidPhysicalBadge_CreatesEntry()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        // Act
        var result = await service.ScanAndCreateTimeEntryAsync("PHYS-BADGE-001", "Physical", "Scanner");

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(1);
        result.BadgeType.Should().Be("Physical");
    }

    [Fact]
    public async Task ScanAndCreateTimeEntryAsync_InvalidBadge_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);

        // Act
        var result = await service.ScanAndCreateTimeEntryAsync("INVALID-BADGE", "Virtual", "Scanner");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task ScanAndCreateTimeEntryAsync_InactiveUser_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var user = await context.Users.FindAsync(1);
        user!.IsActive = false;
        await context.SaveChangesAsync();

        var service = new TimeEntryService(context);

        // Act
        var result = await service.ScanAndCreateTimeEntryAsync(user.BadgeCode, "Virtual", "Scanner");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task ScanAndCreateTimeEntryAsync_FirstScan_CreatesEntryType()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new TimeEntryService(context);
        var user = await context.Users.FindAsync(1);

        // Act - First scan should be Entry (no open session)
        var entry = await service.ScanAndCreateTimeEntryAsync(user!.BadgeCode, "Virtual", "Scanner");

        // Assert
        entry.Should().NotBeNull();
        entry!.EntryType.Should().Be("Entry");

        // Verify work session was created
        var session = await context.WorkSessions
            .FirstOrDefaultAsync(ws => ws.UserId == 1 && ws.ExitTime == null);
        session.Should().NotBeNull();
        session!.IsOpen.Should().BeTrue();
    }

    #endregion
}
