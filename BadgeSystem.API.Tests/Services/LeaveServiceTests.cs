using BadgeSystem.API.Models.DTOs;
using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Services;
using BadgeSystem.API.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BadgeSystem.API.Tests.Services;

public class LeaveServiceTests
{
    private readonly Mock<ILogger<LeaveService>> _mockLogger;

    public LeaveServiceTests()
    {
        _mockLogger = new Mock<ILogger<LeaveService>>();
    }

    // ============ Leave Types Tests ============

    [Fact]
    public async Task GetAllLeaveTypesAsync_IncludesOnlyActive_ReturnsActiveTypes()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var activeType = new LeaveType { Name = "Vacation", Description = "Paid vacation", IsActive = true, RequiresApproval = true, IsPaid = true, CountsTowardsBalance = true };
        var inactiveType = new LeaveType { Name = "Old Type", Description = "Deprecated", IsActive = false, RequiresApproval = false, IsPaid = false, CountsTowardsBalance = false };
        context.LeaveTypes.AddRange(activeType, inactiveType);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllLeaveTypesAsync(includeInactive: false);

        // Assert
        result.Should().NotBeNull();
        result.Should().OnlyContain(t => t.IsActive);
        result.Should().Contain(t => t.Name == "Vacation");
        result.Should().NotContain(t => t.Name == "Old Type");
    }

    [Fact]
    public async Task GetAllLeaveTypesAsync_IncludeInactive_ReturnsAllTypes()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var activeType = new LeaveType { Name = "Sick Leave", IsActive = true, RequiresApproval = false, IsPaid = true, CountsTowardsBalance = true };
        var inactiveType = new LeaveType { Name = "Old Sick", IsActive = false, RequiresApproval = false, IsPaid = false, CountsTowardsBalance = false };
        context.LeaveTypes.AddRange(activeType, inactiveType);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllLeaveTypesAsync(includeInactive: true);

        // Assert
        result.Should().Contain(t => t.IsActive);
        result.Should().Contain(t => !t.IsActive);
        result.Should().HaveCountGreaterThan(1);
    }

    [Fact]
    public async Task GetLeaveTypeByIdAsync_ValidId_ReturnsType()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var leaveType = new LeaveType
        {
            Name = "Personal Leave",
            Description = "Personal days",
            Color = "#FF5733",
            RequiresApproval = true,
            IsPaid = true,
            CountsTowardsBalance = true,
            RequiresAttachment = false,
            MaxDaysPerRequest = 5,
            MinDaysAdvanceNotice = 1,
            IsActive = true
        };
        context.LeaveTypes.Add(leaveType);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetLeaveTypeByIdAsync(leaveType.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Personal Leave");
        result.Description.Should().Be("Personal days");
        result.Color.Should().Be("#FF5733");
        result.RequiresApproval.Should().BeTrue();
    }

    [Fact]
    public async Task GetLeaveTypeByIdAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        // Act
        var result = await service.GetLeaveTypeByIdAsync(999);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateLeaveTypeAsync_ValidDto_CreatesType()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var dto = new CreateLeaveTypeDto
        {
            Name = "Maternity Leave",
            Description = "Maternity leave",
            Color = "#FFC0CB",
            RequiresApproval = true,
            IsPaid = true,
            CountsTowardsBalance = false,
            RequiresAttachment = true,
            MaxDaysPerRequest = 180,
            MinDaysAdvanceNotice = 30,
            IsActive = true
        };

        // Act
        var result = await service.CreateLeaveTypeAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Maternity Leave");
        result.MaxDaysPerRequest.Should().Be(180);

        var persisted = await context.LeaveTypes.FindAsync(result.Id);
        persisted.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdateLeaveTypeAsync_ValidId_UpdatesType()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var leaveType = new LeaveType { Name = "Study Leave", IsActive = true, RequiresApproval = true, IsPaid = false, CountsTowardsBalance = false };
        context.LeaveTypes.Add(leaveType);
        await context.SaveChangesAsync();

        var dto = new UpdateLeaveTypeDto
        {
            Name = "Educational Leave",
            Description = "Updated description",
            Color = "#00FF00",
            RequiresApproval = false,
            IsPaid = true,
            CountsTowardsBalance = true,
            RequiresAttachment = false,
            MaxDaysPerRequest = 10,
            MinDaysAdvanceNotice = 7,
            IsActive = true
        };

        // Act
        var result = await service.UpdateLeaveTypeAsync(leaveType.Id, dto);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Educational Leave");
        result.IsPaid.Should().BeTrue();
    }

    [Fact]
    public async Task UpdateLeaveTypeAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var dto = new UpdateLeaveTypeDto { Name = "Test", RequiresApproval = false, IsPaid = false, CountsTowardsBalance = false, IsActive = true };

        // Act
        var result = await service.UpdateLeaveTypeAsync(999, dto);

        // Assert
        result.Should().BeNull();
    }

    // ============ Leave Balance Tests ============

    [Fact]
    public async Task GetLeaveBalanceByUserAsync_ExistingBalance_ReturnsBalance()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var balance = new LeaveBalance
        {
            UserId = 1,
            Year = DateTime.UtcNow.Year,
            VacationDaysTotal = 26,
            VacationDaysUsed = 5,
            ROLHoursTotal = 104,
            ROLHoursUsed = 8
        };
        context.LeaveBalances.Add(balance);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetLeaveBalanceByUserAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.VacationDaysTotal.Should().Be(26);
        result.VacationDaysUsed.Should().Be(5);
        result.VacationDaysRemaining.Should().Be(21);
    }

    [Fact]
    public async Task GetLeaveBalanceByUserAsync_NoBalance_CreatesDefault()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        // Act
        var result = await service.GetLeaveBalanceByUserAsync(1);

        // Assert
        result.Should().NotBeNull();
        result!.VacationDaysTotal.Should().Be(26); // Default value
        result.ROLHoursTotal.Should().Be(104); // Default value
        result.PermitHoursTotal.Should().Be(88); // Default value
    }

    [Fact]
    public async Task CreateLeaveBalanceAsync_ValidDto_CreatesBalance()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var dto = new CreateLeaveBalanceDto
        {
            UserId = 1,
            Year = 2024,
            VacationDaysTotal = 30,
            VacationDaysPreviousYear = 5,
            ROLHoursTotal = 120,
            PermitHoursTotal = 96,
            OvertimeHoursAccumulated = 20,
            Notes = "Custom balance"
        };

        // Act
        var result = await service.CreateLeaveBalanceAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.VacationDaysTotal.Should().Be(30);
        result.Notes.Should().Be("Custom balance");
    }

    [Fact]
    public async Task UpdateLeaveBalanceAsync_ValidId_UpdatesBalance()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var balance = new LeaveBalance
        {
            UserId = 1,
            Year = 2024,
            VacationDaysTotal = 26,
            VacationDaysUsed = 0
        };
        context.LeaveBalances.Add(balance);
        await context.SaveChangesAsync();

        var dto = new UpdateLeaveBalanceDto
        {
            VacationDaysTotal = 28,
            VacationDaysUsed = 3,
            VacationDaysPreviousYear = 2,
            VacationDaysPreviousYearUsed = 1,
            ROLHoursTotal = 120,
            ROLHoursUsed = 16,
            PermitHoursTotal = 96,
            PermitHoursUsed = 8,
            OvertimeHoursAccumulated = 15,
            OvertimeHoursUsed = 5,
            Notes = "Updated"
        };

        // Act
        var result = await service.UpdateLeaveBalanceAsync(balance.Id, dto);

        // Assert
        result.Should().NotBeNull();
        result!.VacationDaysTotal.Should().Be(28);
        result.VacationDaysUsed.Should().Be(3);
        result.Notes.Should().Be("Updated");
    }

    [Fact]
    public async Task UpdateLeaveBalanceAsync_InvalidId_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var dto = new UpdateLeaveBalanceDto { VacationDaysTotal = 26, VacationDaysUsed = 0, ROLHoursTotal = 104, ROLHoursUsed = 0, PermitHoursTotal = 88, PermitHoursUsed = 0, OvertimeHoursAccumulated = 0, OvertimeHoursUsed = 0 };

        // Act
        var result = await service.UpdateLeaveBalanceAsync(999, dto);

        // Assert
        result.Should().BeNull();
    }

    // ============ Leave Requests Tests ============

    [Fact]
    public async Task CreateLeaveRequestAsync_ValidDto_CreatesRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        // Create balance first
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
        var result = await service.CreateLeaveRequestAsync(dto, 1);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("Pending");
        result.TotalDays.Should().BeGreaterThan(0);
        result.Reason.Should().Be("Vacation");
    }

    [Fact]
    public async Task CreateLeaveRequestAsync_HalfDay_SetsCorrectDays()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var balance = new LeaveBalance { UserId = 1, Year = DateTime.UtcNow.Year, VacationDaysTotal = 26 };
        context.LeaveBalances.Add(balance);

        var leaveType = new LeaveType { Name = "Ferie", IsActive = true, CountsTowardsBalance = true, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);
        await context.SaveChangesAsync();

        var dto = new CreateLeaveRequestDto
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = DateTime.UtcNow.AddDays(5),
            EndDate = DateTime.UtcNow.AddDays(5),
            IsHalfDay = true,
            HalfDayPeriod = "Morning",
            Reason = "Doctor appointment"
        };

        // Act
        var result = await service.CreateLeaveRequestAsync(dto, 1);

        // Assert
        result.Should().NotBeNull();
        result.TotalDays.Should().Be(0.5m);
        result.IsHalfDay.Should().BeTrue();
        result.HalfDayPeriod.Should().Be("Morning");
    }

    [Fact]
    public async Task ApproveLeaveRequestAsync_PendingRequest_ApprovesAndUpdatesBalance()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var balance = new LeaveBalance { UserId = 1, Year = DateTime.UtcNow.Year, VacationDaysTotal = 26, VacationDaysPending = 5 };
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

        var dto = new ApproveLeaveRequestDto { ManagerNotes = "Approved for vacation" };

        // Act
        var result = await service.ApproveLeaveRequestAsync(request.Id, 2, dto);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be("Approved");
        result.ApprovedByUserId.Should().Be(2);
        result.ApprovedDate.Should().NotBeNull();

        var updatedBalance = await context.LeaveBalances.FindAsync(balance.Id);
        updatedBalance!.VacationDaysUsed.Should().Be(5);
    }

    [Fact]
    public async Task ApproveLeaveRequestAsync_NonPendingRequest_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var leaveType = new LeaveType { Name = "Test", IsActive = true, CountsTowardsBalance = false, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var request = new LeaveRequest
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow,
            TotalDays = 1,
            Status = "Approved" // Already approved
        };
        context.LeaveRequests.Add(request);
        await context.SaveChangesAsync();

        var dto = new ApproveLeaveRequestDto { ManagerNotes = "Test" };

        // Act
        var result = await service.ApproveLeaveRequestAsync(request.Id, 2, dto);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task RejectLeaveRequestAsync_PendingRequest_RejectsRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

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
        var result = await service.RejectLeaveRequestAsync(request.Id, 2, dto);

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be("Rejected");
        result.RejectionReason.Should().Be("Not enough coverage");
    }

    [Fact]
    public async Task CancelLeaveRequestAsync_PendingRequest_CancelsRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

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
        var result = await service.CancelLeaveRequestAsync(request.Id, 1);

        // Assert
        result.Should().BeTrue();

        var cancelled = await context.LeaveRequests.FindAsync(request.Id);
        cancelled!.Status.Should().Be("Cancelled");
    }

    [Fact]
    public async Task CancelLeaveRequestAsync_WrongUser_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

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
        var result = await service.CancelLeaveRequestAsync(request.Id, 2); // Different user

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteLeaveRequestAsync_ValidId_DeletesRequest()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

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
        var result = await service.DeleteLeaveRequestAsync(request.Id);

        // Assert
        result.Should().BeTrue();

        var deleted = await context.LeaveRequests.FindAsync(request.Id);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task DeleteLeaveRequestAsync_InvalidId_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        // Act
        var result = await service.DeleteLeaveRequestAsync(999);

        // Assert
        result.Should().BeFalse();
    }

    // ============ Public Holidays Tests ============

    [Fact]
    public async Task GetPublicHolidaysAsync_ReturnsHolidaysForYear()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var currentYear = DateTime.UtcNow.Year;
        var holiday1 = new PublicHoliday { Name = "New Year", Date = new DateTime(currentYear, 1, 1), Year = currentYear, IsNational = true };
        var holiday2 = new PublicHoliday { Name = "Christmas", Date = new DateTime(currentYear, 12, 25), Year = currentYear, IsNational = true };
        var oldHoliday = new PublicHoliday { Name = "Old Holiday", Date = new DateTime(currentYear - 1, 1, 1), Year = currentYear - 1, IsNational = false };

        context.PublicHolidays.AddRange(holiday1, holiday2, oldHoliday);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetPublicHolidaysAsync(currentYear);

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(h => h.Year == currentYear);
        result.Should().Contain(h => h.Name == "New Year");
        result.Should().Contain(h => h.Name == "Christmas");
    }

    [Fact]
    public async Task CreatePublicHolidayAsync_ValidDto_CreatesHoliday()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var dto = new CreatePublicHolidayDto
        {
            Name = "Independence Day",
            Date = new DateTime(2024, 6, 2),
            IsRecurring = true,
            IsNational = true,
            Description = "National holiday"
        };

        // Act
        var result = await service.CreatePublicHolidayAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Independence Day");
        result.Year.Should().Be(2024);
        result.IsRecurring.Should().BeTrue();
        result.IsNational.Should().BeTrue();
    }

    [Fact]
    public async Task DeletePublicHolidayAsync_ValidId_DeletesHoliday()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var holiday = new PublicHoliday { Name = "Test Holiday", Date = DateTime.UtcNow, Year = DateTime.UtcNow.Year, IsNational = false };
        context.PublicHolidays.Add(holiday);
        await context.SaveChangesAsync();

        // Act
        var result = await service.DeletePublicHolidayAsync(holiday.Id);

        // Assert
        result.Should().BeTrue();

        var deleted = await context.PublicHolidays.FindAsync(holiday.Id);
        deleted.Should().BeNull();
    }

    [Fact]
    public async Task DeletePublicHolidayAsync_InvalidId_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        // Act
        var result = await service.DeletePublicHolidayAsync(999);

        // Assert
        result.Should().BeFalse();
    }

    // ============ Query/Filter Tests ============

    [Fact]
    public async Task GetAllLeaveRequestsAsync_FilterByUser_ReturnsUserRequests()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var leaveType = new LeaveType { Name = "Test", IsActive = true, CountsTowardsBalance = false, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var request1 = new LeaveRequest { UserId = 1, LeaveTypeId = leaveType.Id, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow, TotalDays = 1, Status = "Pending" };
        var request2 = new LeaveRequest { UserId = 2, LeaveTypeId = leaveType.Id, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow, TotalDays = 1, Status = "Pending" };
        context.LeaveRequests.AddRange(request1, request2);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllLeaveRequestsAsync(userId: 1);

        // Assert
        result.Should().OnlyContain(r => r.UserId == 1);
    }

    [Fact]
    public async Task GetAllLeaveRequestsAsync_FilterByStatus_ReturnsMatchingRequests()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var leaveType = new LeaveType { Name = "Test", IsActive = true, CountsTowardsBalance = false, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var pending = new LeaveRequest { UserId = 1, LeaveTypeId = leaveType.Id, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow, TotalDays = 1, Status = "Pending" };
        var approved = new LeaveRequest { UserId = 1, LeaveTypeId = leaveType.Id, StartDate = DateTime.UtcNow, EndDate = DateTime.UtcNow, TotalDays = 1, Status = "Approved" };
        context.LeaveRequests.AddRange(pending, approved);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllLeaveRequestsAsync(status: "Approved");

        // Assert
        result.Should().OnlyContain(r => r.Status == "Approved");
    }

    [Fact]
    public async Task GetAllLeaveBalancesAsync_FilterByDepartment_ReturnsDepartmentBalances()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var year = DateTime.UtcNow.Year;
        var balance1 = new LeaveBalance { UserId = 1, Year = year, VacationDaysTotal = 26 }; // User 1 is in Dept 1
        var balance2 = new LeaveBalance { UserId = 2, Year = year, VacationDaysTotal = 26 }; // User 2 is in Dept 2
        context.LeaveBalances.AddRange(balance1, balance2);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetAllLeaveBalancesAsync(year, departmentId: 1);

        // Assert
        result.Should().OnlyContain(b => b.UserId == 1);
    }

    [Fact]
    public async Task GetCalendarEventsAsync_ReturnsEventsInDateRange()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new LeaveService(context, _mockLogger.Object);

        var leaveType = new LeaveType { Name = "Vacation", Color = "#FF0000", IsActive = true, CountsTowardsBalance = true, RequiresApproval = true, IsPaid = true };
        context.LeaveTypes.Add(leaveType);

        var startDate = new DateTime(2024, 6, 1);
        var endDate = new DateTime(2024, 6, 30);

        var inRange = new LeaveRequest
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = new DateTime(2024, 6, 10),
            EndDate = new DateTime(2024, 6, 15),
            TotalDays = 5,
            Status = "Approved"
        };

        var outOfRange = new LeaveRequest
        {
            UserId = 1,
            LeaveTypeId = leaveType.Id,
            StartDate = new DateTime(2024, 7, 10),
            EndDate = new DateTime(2024, 7, 15),
            TotalDays = 5,
            Status = "Approved"
        };

        context.LeaveRequests.AddRange(inRange, outOfRange);
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetCalendarEventsAsync(startDate, endDate);

        // Assert
        result.Should().HaveCount(1);
        result.Should().Contain(e => e.LeaveRequestId == inRange.Id);
        result.Should().NotContain(e => e.LeaveRequestId == outOfRange.Id);
    }
}
