using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Services;
using BadgeSystem.API.Tests.Helpers;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace BadgeSystem.API.Tests.Services;

public class BadgeServiceTests
{
    [Fact]
    public async Task CreatePhysicalBadgeAsync_ValidUser_CreatesBadge()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.CreatePhysicalBadgeAsync(1, "BADGE-NEW-001");

        // Assert
        result.Should().NotBeNull();
        result!.UserId.Should().Be(1);
        result.BadgeCode.Should().Be("BADGE-NEW-001");
        result.IsActive.Should().BeTrue();
        result.AssignedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task CreatePhysicalBadgeAsync_InvalidUser_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.CreatePhysicalBadgeAsync(999, "BADGE-NEW-002");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreatePhysicalBadgeAsync_DuplicateBadgeCode_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // First badge
        await service.CreatePhysicalBadgeAsync(1, "BADGE-DUPLICATE");

        // Act - Try to create duplicate
        var result = await service.CreatePhysicalBadgeAsync(2, "BADGE-DUPLICATE");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreatePhysicalBadgeAsync_PersistsToDatabase()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.CreatePhysicalBadgeAsync(1, "BADGE-PERSIST");

        // Assert
        var persisted = await context.PhysicalBadges
            .FirstOrDefaultAsync(pb => pb.BadgeCode == "BADGE-PERSIST");
        persisted.Should().NotBeNull();
        persisted!.Id.Should().Be(result!.Id);
    }

    [Fact]
    public async Task CreatePhysicalBadgeAsync_SetsActiveByDefault()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.CreatePhysicalBadgeAsync(1, "BADGE-ACTIVE");

        // Assert
        result.Should().NotBeNull();
        result!.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task GetUserPhysicalBadgesAsync_UserWithBadges_ReturnsBadges()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Create multiple badges for same user
        await service.CreatePhysicalBadgeAsync(1, "BADGE-1A");
        await service.CreatePhysicalBadgeAsync(1, "BADGE-1B");

        // Act
        var result = await service.GetUserPhysicalBadgesAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCountGreaterThan(1); // At least 2 (plus seed data)
    }

    [Fact]
    public async Task GetUserPhysicalBadgesAsync_UserWithNoBadges_ReturnsEmptyList()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act - User 2 has no physical badges
        var result = await service.GetUserPhysicalBadgesAsync(2);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetUserPhysicalBadgesAsync_InvalidUser_ReturnsEmptyList()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.GetUserPhysicalBadgesAsync(999);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetPhysicalBadgeByCodeAsync_ValidActiveCode_ReturnsBadge()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        await service.CreatePhysicalBadgeAsync(1, "BADGE-FIND");

        // Act
        var result = await service.GetPhysicalBadgeByCodeAsync("BADGE-FIND");

        // Assert
        result.Should().NotBeNull();
        result!.BadgeCode.Should().Be("BADGE-FIND");
        result.User.Should().NotBeNull();
        result.User!.Id.Should().Be(1);
    }

    [Fact]
    public async Task GetPhysicalBadgeByCodeAsync_InvalidCode_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.GetPhysicalBadgeByCodeAsync("NONEXISTENT");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPhysicalBadgeByCodeAsync_InactiveBadge_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        var badge = await service.CreatePhysicalBadgeAsync(1, "BADGE-INACTIVE");
        await service.DeactivatePhysicalBadgeAsync(badge!.Id);

        // Act
        var result = await service.GetPhysicalBadgeByCodeAsync("BADGE-INACTIVE");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetPhysicalBadgeByCodeAsync_IncludesUserData()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        await service.CreatePhysicalBadgeAsync(1, "BADGE-USER");

        // Act
        var result = await service.GetPhysicalBadgeByCodeAsync("BADGE-USER");

        // Assert
        result.Should().NotBeNull();
        result!.User.Should().NotBeNull();
        result.User!.Username.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetUserByBadgeCodeAsync_VirtualBadge_ReturnsUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        var user = await context.Users.FindAsync(1);

        // Act - Use virtual badge code
        var result = await service.GetUserByBadgeCodeAsync(user!.BadgeCode);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Username.Should().Be("admin");
    }

    [Fact]
    public async Task GetUserByBadgeCodeAsync_PhysicalBadge_ReturnsUser()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        await service.CreatePhysicalBadgeAsync(2, "BADGE-PHYSICAL");

        // Act
        var result = await service.GetUserByBadgeCodeAsync("BADGE-PHYSICAL");

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(2);
    }

    [Fact]
    public async Task GetUserByBadgeCodeAsync_InvalidCode_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.GetUserByBadgeCodeAsync("INVALID-CODE");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetUserByBadgeCodeAsync_InactiveUser_ReturnsNull()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        var user = await context.Users.FindAsync(1);
        user!.IsActive = false;
        await context.SaveChangesAsync();

        // Act
        var result = await service.GetUserByBadgeCodeAsync(user.BadgeCode);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task DeactivatePhysicalBadgeAsync_ValidBadge_DeactivatesBadge()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        var badge = await service.CreatePhysicalBadgeAsync(1, "BADGE-DEACTIVATE");

        // Act
        var result = await service.DeactivatePhysicalBadgeAsync(badge!.Id);

        // Assert
        result.Should().BeTrue();
        var deactivated = await context.PhysicalBadges.FindAsync(badge.Id);
        deactivated!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task DeactivatePhysicalBadgeAsync_InvalidBadge_ReturnsFalse()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.DeactivatePhysicalBadgeAsync(999);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task DeactivatePhysicalBadgeAsync_PersistsChange()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        var badge = await service.CreatePhysicalBadgeAsync(1, "BADGE-PERSIST-DEACTIVATE");

        // Act
        await service.DeactivatePhysicalBadgeAsync(badge!.Id);

        // Assert
        var persisted = await context.PhysicalBadges.FindAsync(badge.Id);
        persisted.Should().NotBeNull();
        persisted!.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task GetAllPhysicalBadgesAsync_ReturnsAllBadges()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        await service.CreatePhysicalBadgeAsync(1, "BADGE-ALL-1");
        await service.CreatePhysicalBadgeAsync(2, "BADGE-ALL-2");

        // Act
        var result = await service.GetAllPhysicalBadgesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCountGreaterThan(1); // At least 2 plus seed data
    }

    [Fact]
    public async Task GetAllPhysicalBadgesAsync_IncludesUserData()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        await service.CreatePhysicalBadgeAsync(1, "BADGE-INCLUDE");

        // Act
        var result = await service.GetAllPhysicalBadgesAsync();

        // Assert
        result.Should().NotBeEmpty();
        result.Should().AllSatisfy(badge =>
        {
            badge.User.Should().NotBeNull();
        });
    }

    [Fact]
    public async Task GetAllPhysicalBadgesAsync_IncludesActiveAndInactiveBadges()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateSeededDbContext();
        var service = new BadgeService(context);

        var activeBadge = await service.CreatePhysicalBadgeAsync(1, "BADGE-ACTIVE-1");
        var inactiveBadge = await service.CreatePhysicalBadgeAsync(2, "BADGE-INACTIVE-1");
        await service.DeactivatePhysicalBadgeAsync(inactiveBadge!.Id);

        // Act
        var result = await service.GetAllPhysicalBadgesAsync();

        // Assert
        result.Should().Contain(b => b.Id == activeBadge!.Id && b.IsActive);
        result.Should().Contain(b => b.Id == inactiveBadge.Id && !b.IsActive);
    }

    [Fact]
    public async Task GetAllPhysicalBadgesAsync_EmptyDatabase_ReturnsEmptyList()
    {
        // Arrange
        using var context = TestDbContextFactory.CreateInMemoryDbContext();
        var service = new BadgeService(context);

        // Act
        var result = await service.GetAllPhysicalBadgesAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }
}
