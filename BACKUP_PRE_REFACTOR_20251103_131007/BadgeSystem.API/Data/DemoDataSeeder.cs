using BadgeSystem.API.Models.Entities;
using BadgeSystem.API.Utils;
using Microsoft.Extensions.Logging;

namespace BadgeSystem.API.Data;

public static class DemoDataSeeder
{
    public static async Task SeedDemoData(ApplicationDbContext context, ILogger logger)
    {
        if (context.Users.Count() > 3) // Se ci sono già più di 3 utenti, skip seeding
        {
            logger.LogInformation("Database already contains data. Skipping demo data seeding.");
            return;
        }

        logger.LogInformation("Starting demo data seeding...");

        // 1. DIPARTIMENTI
        var departments = new List<Department>();
        if (!context.Departments.Any(d => d.Name == "Produzione"))
        {
            departments.AddRange(new[]
            {
                new Department { Name = "Produzione", Description = "Reparto produzione", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Department { Name = "Logistica", Description = "Gestione magazzino e trasporti", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Department { Name = "Amministrazione", Description = "Ufficio amministrativo", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            });
            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {departments.Count} departments");
        }

        // 2. UTENTI/DIPENDENTI
        var users = new List<User>();
        if (context.Users.Count() == 3) // Solo i 3 utenti base esistono
        {
            var prodDept = context.Departments.FirstOrDefault(d => d.Name == "Produzione");
            var logDept = context.Departments.FirstOrDefault(d => d.Name == "Logistica");
            var adminDept = context.Departments.FirstOrDefault(d => d.Name == "Amministrazione");

            users.AddRange(new[]
            {
                new User
                {
                    Username = "gverdi", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Email = "g.verdi@smarttimbra.com", FirstName = "Giuseppe", LastName = "Verdi",
                    BadgeCode = BadgeHelper.GenerateBadgeCode(), Role = "Employee",
                    DepartmentId = prodDept?.Id, IsActive = true,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "frusso", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Email = "f.russo@smarttimbra.com", FirstName = "Francesco", LastName = "Russo",
                    BadgeCode = BadgeHelper.GenerateBadgeCode(), Role = "Employee",
                    DepartmentId = prodDept?.Id, IsActive = true,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "aferrari", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Email = "a.ferrari@smarttimbra.com", FirstName = "Anna", LastName = "Ferrari",
                    BadgeCode = BadgeHelper.GenerateBadgeCode(), Role = "Employee",
                    DepartmentId = prodDept?.Id, IsActive = true,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "mesposito", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Email = "m.esposito@smarttimbra.com", FirstName = "Marco", LastName = "Esposito",
                    BadgeCode = BadgeHelper.GenerateBadgeCode(), Role = "Manager",
                    DepartmentId = logDept?.Id, IsActive = true,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "gromano", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Email = "g.romano@smarttimbra.com", FirstName = "Giulia", LastName = "Romano",
                    BadgeCode = BadgeHelper.GenerateBadgeCode(), Role = "Employee",
                    DepartmentId = logDept?.Id, IsActive = true,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "pcolombο", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Email = "p.colombo@smarttimbra.com", FirstName = "Paolo", LastName = "Colombo",
                    BadgeCode = BadgeHelper.GenerateBadgeCode(), Role = "Employee",
                    DepartmentId = logDept?.Id, IsActive = true,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "sricci", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Email = "s.ricci@smarttimbra.com", FirstName = "Sara", LastName = "Ricci",
                    BadgeCode = BadgeHelper.GenerateBadgeCode(), Role = "Employee",
                    DepartmentId = adminDept?.Id, IsActive = true,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                },
                new User
                {
                    Username = "amarino", PasswordHash = BCrypt.Net.BCrypt.HashPassword("password123"),
                    Email = "a.marino@smarttimbra.com", FirstName = "Alessandro", LastName = "Marino",
                    BadgeCode = BadgeHelper.GenerateBadgeCode(), Role = "Employee",
                    DepartmentId = adminDept?.Id, IsActive = true,
                    CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
                }
            });
            context.Users.AddRange(users);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {users.Count} additional users");
        }

        // 3. HR SETTINGS
        if (!context.HRSettings.Any())
        {
            var hrSettings = new HRSettings
            {
                IsEnabled = true,
                OvertimeThresholdMinutes = 30,
                WeeklyWorkHours = 40,
                DailyWorkHours = 8,
                BreakMinutes = 60,
                OvertimeCalculationMode = "daily",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.HRSettings.Add(hrSettings);
            await context.SaveChangesAsync();
            logger.LogInformation("Created HR Settings");
        }

        // 4. WORK SCHEDULES
        if (!context.WorkSchedules.Any())
        {
            var allUsers = context.Users.ToList();
            var schedules = new List<WorkSchedule>();

            // Full-time schedule (40h)
            var fullTimeUsers = allUsers.Take(5).ToList();
            foreach (var user in fullTimeUsers)
            {
                var schedule = new WorkSchedule
                {
                    UserId = user.Id,
                    Name = "Full-time Standard",
                    IsActive = true,
                    WeeklyHours = 40.00m,
                    EffectiveFrom = DateTime.UtcNow.AddMonths(-1),
                    EffectiveTo = null
                };
                schedules.Add(schedule);
                context.WorkSchedules.Add(schedule);
                await context.SaveChangesAsync();

                // Rules for Monday to Friday: 9:00-18:00 with 1h break
                for (int day = 1; day <= 5; day++)
                {
                    context.WorkScheduleRules.Add(new WorkScheduleRule
                    {
                        WorkScheduleId = schedule.Id,
                        DayOfWeek = day,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(18, 0, 0),
                        BreakStart = new TimeSpan(13, 0, 0),
                        BreakEnd = new TimeSpan(14, 0, 0),
                        ExpectedHours = 8.00m,
                        IsWorkingDay = true
                    });
                }
                await context.SaveChangesAsync();
            }

            // Part-time schedule (24h)
            var partTimeUsers = allUsers.Skip(5).Take(3).ToList();
            foreach (var user in partTimeUsers)
            {
                var schedule = new WorkSchedule
                {
                    UserId = user.Id,
                    Name = "Part-time 24h",
                    IsActive = true,
                    WeeklyHours = 24.00m,
                    EffectiveFrom = DateTime.UtcNow.AddMonths(-1),
                    EffectiveTo = null
                };
                schedules.Add(schedule);
                context.WorkSchedules.Add(schedule);
                await context.SaveChangesAsync();

                // Rules for Monday to Friday: 9:00-13:30 (4.5h/day)
                for (int day = 1; day <= 5; day++)
                {
                    context.WorkScheduleRules.Add(new WorkScheduleRule
                    {
                        WorkScheduleId = schedule.Id,
                        DayOfWeek = day,
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(13, 30, 0),
                        BreakStart = null,
                        BreakEnd = null,
                        ExpectedHours = 4.50m,
                        IsWorkingDay = true
                    });
                }
                // Saturday and Sunday off
                for (int day = 6; day <= 7; day++)
                {
                    context.WorkScheduleRules.Add(new WorkScheduleRule
                    {
                        WorkScheduleId = schedule.Id,
                        DayOfWeek = day,
                        StartTime = TimeSpan.Zero,
                        EndTime = TimeSpan.Zero,
                        BreakStart = null,
                        BreakEnd = null,
                        ExpectedHours = 0.00m,
                        IsWorkingDay = false
                    });
                }
                await context.SaveChangesAsync();
            }

            logger.LogInformation($"Created {schedules.Count} work schedules with rules");
        }

        // 5. SITES
        if (!context.Sites.Any())
        {
            var manager = context.Users.FirstOrDefault(u => u.Role == "Manager");
            var sites = new List<Site>
            {
                new Site
                {
                    Name = "Sede Principale Milano",
                    Code = "MI-001",
                    Address = "Via Torino 51",
                    City = "Milano",
                    PostalCode = "20123",
                    Country = "Italia",
                    Latitude = 45.4654219m,
                    Longitude = 9.1859243m,
                    SiteManagerId = manager?.Id,
                    IsActive = true,
                    Notes = "Sede principale con uffici amministrativi",
                    CreatedAt = DateTime.UtcNow
                },
                new Site
                {
                    Name = "Stabilimento Produzione Bergamo",
                    Code = "BG-002",
                    Address = "Via Borgo Palazzo 201",
                    City = "Bergamo",
                    PostalCode = "24125",
                    Country = "Italia",
                    Latitude = 45.698264m,
                    Longitude = 9.6772698m,
                    IsActive = true,
                    Notes = "Stabilimento produttivo principale",
                    CreatedAt = DateTime.UtcNow
                },
                new Site
                {
                    Name = "Magazzino Logistico Brescia",
                    Code = "BS-003",
                    Address = "Via Orzinuovi 20",
                    City = "Brescia",
                    PostalCode = "25125",
                    Country = "Italia",
                    Latitude = 45.5416214m,
                    Longitude = 10.2118653m,
                    IsActive = true,
                    Notes = "Hub logistico e magazzino centrale",
                    CreatedAt = DateTime.UtcNow
                },
                new Site
                {
                    Name = "Ufficio Commerciale Roma",
                    Code = "RM-004",
                    Address = "Via Nazionale 91",
                    City = "Roma",
                    PostalCode = "00184",
                    Country = "Italia",
                    Latitude = 41.8967068m,
                    Longitude = 12.4822021m,
                    IsActive = true,
                    Notes = "Ufficio vendite e customer care",
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Sites.AddRange(sites);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {sites.Count} sites");
        }

        // 6. EMPLOYEE GROUPS
        if (!context.EmployeeGroups.Any())
        {
            var manager = context.Users.FirstOrDefault(u => u.Role == "Manager");
            var defaultSite = context.Sites.FirstOrDefault();
            var groups = new List<EmployeeGroup>
            {
                new EmployeeGroup
                {
                    Name = "Team Produzione A",
                    Description = "Squadra produzione turno mattina",
                    GroupLeaderId = manager?.Id,
                    DefaultSiteId = defaultSite?.Id,
                    Color = "#667eea",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new EmployeeGroup
                {
                    Name = "Team Logistica",
                    Description = "Gruppo gestione magazzino e spedizioni",
                    GroupLeaderId = manager?.Id,
                    DefaultSiteId = defaultSite?.Id,
                    Color = "#f093fb",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new EmployeeGroup
                {
                    Name = "Team Manutenzione",
                    Description = "Tecnici manutenzione impianti",
                    DefaultSiteId = defaultSite?.Id,
                    Color = "#4facfe",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.EmployeeGroups.AddRange(groups);
            await context.SaveChangesAsync();

            // Assegna membri ai gruppi
            var allUsers = context.Users.Where(u => u.Role == "Employee").ToList();
            var groupList = context.EmployeeGroups.ToList();

            for (int i = 0; i < allUsers.Count && i < groupList.Count * 3; i++)
            {
                var groupIndex = i % groupList.Count;
                context.UserGroups.Add(new UserGroup
                {
                    UserId = allUsers[i].Id,
                    EmployeeGroupId = groupList[groupIndex].Id,
                    JoinedAt = DateTime.UtcNow.AddMonths(-2),
                    RoleInGroup = i % 4 == 0 ? "leader" : "member"
                });
            }
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {groups.Count} employee groups with members");
        }

        // 7. VEHICLES
        if (!context.Vehicles.Any())
        {
            var sites = context.Sites.ToList();
            var today = DateTime.Today;

            var vehicles = new List<Vehicle>
            {
                new Vehicle
                {
                    LicensePlate = "AB123CD",
                    VehicleType = "Car",
                    Brand = "Fiat",
                    Model = "500X",
                    Year = 2021,
                    Color = "Bianco",
                    CurrentSiteId = sites[0].Id,
                    Status = "available",
                    Mileage = 45000,
                    LastMaintenanceDate = today.AddMonths(-2),
                    NextMaintenanceDate = today.AddMonths(4),
                    InsuranceExpiryDate = today.AddMonths(-1), // SCADUTA!
                    TaxExpiryDate = today.AddMonths(3),
                    InspectionExpiryDate = today.AddMonths(8),
                    Notes = "Auto aziendale uso ufficio",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    LicensePlate = "EF456GH",
                    VehicleType = "Van",
                    Brand = "Ford",
                    Model = "Transit",
                    Year = 2020,
                    Color = "Bianco",
                    CurrentSiteId = sites[1].Id,
                    Status = "in_use",
                    Mileage = 78000,
                    LastMaintenanceDate = today.AddMonths(-1),
                    NextMaintenanceDate = today.AddMonths(5),
                    InsuranceExpiryDate = today.AddMonths(6),
                    TaxExpiryDate = today.AddDays(25), // IN SCADENZA!
                    InspectionExpiryDate = today.AddMonths(4),
                    Notes = "Furgone trasporti",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    LicensePlate = "IL789MN",
                    VehicleType = "Car",
                    Brand = "Volkswagen",
                    Model = "Golf",
                    Year = 2022,
                    Color = "Grigio",
                    CurrentSiteId = sites[0].Id,
                    Status = "available",
                    Mileage = 28000,
                    LastMaintenanceDate = today.AddMonths(-3),
                    NextMaintenanceDate = today.AddMonths(3),
                    InsuranceExpiryDate = today.AddMonths(10),
                    TaxExpiryDate = today.AddMonths(7),
                    InspectionExpiryDate = today.AddMonths(14),
                    Notes = "Auto commerciale",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    LicensePlate = "OP012QR",
                    VehicleType = "Truck",
                    Brand = "Iveco",
                    Model = "Daily",
                    Year = 2019,
                    Color = "Bianco",
                    CurrentSiteId = sites[2].Id,
                    Status = "maintenance",
                    Mileage = 125000,
                    LastMaintenanceDate = today.AddDays(-5),
                    NextMaintenanceDate = today.AddMonths(6),
                    InsuranceExpiryDate = today.AddMonths(4),
                    TaxExpiryDate = today.AddDays(15), // IN SCADENZA!
                    InspectionExpiryDate = today.AddMonths(2),
                    Notes = "Camion trasporti pesanti",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    LicensePlate = "ST345UV",
                    VehicleType = "Car",
                    Brand = "Renault",
                    Model = "Clio",
                    Year = 2023,
                    Color = "Rosso",
                    CurrentSiteId = sites[0].Id,
                    Status = "available",
                    Mileage = 12000,
                    LastMaintenanceDate = today.AddMonths(-1),
                    NextMaintenanceDate = today.AddMonths(11),
                    InsuranceExpiryDate = today.AddMonths(11),
                    TaxExpiryDate = today.AddMonths(10),
                    InspectionExpiryDate = today.AddMonths(23),
                    Notes = "Auto nuova per commerciali",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                },
                new Vehicle
                {
                    LicensePlate = "WX678YZ",
                    VehicleType = "Van",
                    Brand = "Mercedes",
                    Model = "Sprinter",
                    Year = 2018,
                    Color = "Nero",
                    CurrentSiteId = sites[1].Id,
                    Status = "available",
                    Mileage = 95000,
                    LastMaintenanceDate = today.AddMonths(-4),
                    NextMaintenanceDate = today.AddMonths(2),
                    InsuranceExpiryDate = today.AddMonths(5),
                    TaxExpiryDate = today.AddDays(-10), // SCADUTO!
                    InspectionExpiryDate = today.AddMonths(3),
                    Notes = "Furgone attrezzato",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                }
            };
            context.Vehicles.AddRange(vehicles);
            await context.SaveChangesAsync();

            // Vehicle Assignments
            var employees = context.Users.Where(u => u.Role == "Employee").Take(2).ToList();
            if (employees.Count >= 2)
            {
                // Assegna veicolo 2 (in_use)
                context.VehicleAssignments.Add(new VehicleAssignment
                {
                    VehicleId = vehicles[1].Id,
                    UserId = employees[0].Id,
                    AssignedAt = today.AddDays(-10),
                    ReturnedAt = null,
                    Purpose = "Trasporto materiali",
                    StartingMileage = 77500,
                    EndingMileage = null,
                    Notes = "Consegne settimanali"
                });

                // Assegna storico per veicolo 1
                context.VehicleAssignments.Add(new VehicleAssignment
                {
                    VehicleId = vehicles[0].Id,
                    UserId = employees[1].Id,
                    AssignedAt = today.AddMonths(-2),
                    ReturnedAt = today.AddMonths(-1),
                    Purpose = "Trasferta Roma",
                    StartingMileage = 43000,
                    EndingMileage = 45000,
                    Notes = "Completata"
                });
                await context.SaveChangesAsync();
            }

            logger.LogInformation($"Created {vehicles.Count} vehicles with assignments");
        }

        logger.LogInformation("Demo data seeding completed successfully!");
    }
}
