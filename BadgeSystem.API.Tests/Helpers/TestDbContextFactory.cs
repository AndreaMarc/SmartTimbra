using BadgeSystem.API.Data;
using BadgeSystem.API.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BadgeSystem.API.Tests.Helpers;

/// <summary>
/// Factory per creare istanze di ApplicationDbContext in-memory per i test
/// </summary>
public static class TestDbContextFactory
{
    /// <summary>
    /// Crea un nuovo DbContext in-memory con un database univoco
    /// </summary>
    public static ApplicationDbContext CreateInMemoryDbContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);

        // Assicura che il database sia creato
        context.Database.EnsureCreated();

        return context;
    }

    /// <summary>
    /// Crea un DbContext pre-popolato con dati di test base
    /// </summary>
    public static ApplicationDbContext CreateSeededDbContext()
    {
        var context = CreateInMemoryDbContext();
        SeedTestData(context);
        return context;
    }

    /// <summary>
    /// Popola il database con dati di test base
    /// </summary>
    private static void SeedTestData(ApplicationDbContext context)
    {
        // Aggiungi dipartimenti di test
        var departments = new[]
        {
            new Department { Id = 1, Name = "IT", Description = "IT Department" },
            new Department { Id = 2, Name = "HR", Description = "Human Resources" },
            new Department { Id = 3, Name = "Sales", Description = "Sales Department" }
        };
        context.Departments.AddRange(departments);

        // Aggiungi utenti di test con password BCrypt
        // Password per tutti gli utenti: "Password123!"
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");

        var users = new[]
        {
            new User
            {
                Id = 1,
                FirstName = "Admin",
                LastName = "User",
                Username = "admin",
                Email = "admin@test.com",
                PasswordHash = passwordHash,
                Role = "Admin",
                BadgeCode = "ADM001",
                DepartmentId = 1,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = 2,
                FirstName = "Manager",
                LastName = "User",
                Username = "manager",
                Email = "manager@test.com",
                PasswordHash = passwordHash,
                Role = "Manager",
                BadgeCode = "MGR001",
                DepartmentId = 2,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new User
            {
                Id = 3,
                FirstName = "Employee",
                LastName = "User",
                Username = "employee",
                Email = "employee@test.com",
                PasswordHash = passwordHash,
                Role = "Employee",
                BadgeCode = "EMP001",
                DepartmentId = 3,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };
        context.Users.AddRange(users);

        // Aggiungi badge fisici di test
        var physicalBadges = new[]
        {
            new PhysicalBadge
            {
                Id = 1,
                BadgeCode = "PHYS-BADGE-001",
                UserId = 1,
                IsActive = true,
                AssignedAt = DateTime.UtcNow
            }
        };
        context.PhysicalBadges.AddRange(physicalBadges);

        context.SaveChanges();
    }
}
