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

        // 8. LEAVE TYPES
        if (!context.LeaveTypes.Any())
        {
            var leaveTypes = new List<LeaveType>
            {
                new LeaveType
                {
                    Name = "Ferie",
                    Description = "Ferie annuali retribuite",
                    Color = "#10b981",
                    RequiresApproval = true,
                    IsPaid = true,
                    CountsTowardsBalance = true,
                    RequiresAttachment = false,
                    MaxDaysPerRequest = 20,
                    MinDaysAdvanceNotice = 3,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LeaveType
                {
                    Name = "Permesso ROL",
                    Description = "Riduzione Orario di Lavoro",
                    Color = "#3b82f6",
                    RequiresApproval = true,
                    IsPaid = true,
                    CountsTowardsBalance = true,
                    RequiresAttachment = false,
                    MaxDaysPerRequest = 2,
                    MinDaysAdvanceNotice = 1,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LeaveType
                {
                    Name = "Malattia",
                    Description = "Assenza per malattia",
                    Color = "#ef4444",
                    RequiresApproval = false,
                    IsPaid = true,
                    CountsTowardsBalance = false,
                    RequiresAttachment = true,
                    MaxDaysPerRequest = null,
                    MinDaysAdvanceNotice = 0,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new LeaveType
                {
                    Name = "Permesso Non Retribuito",
                    Description = "Permesso senza retribuzione",
                    Color = "#64748b",
                    RequiresApproval = true,
                    IsPaid = false,
                    CountsTowardsBalance = false,
                    RequiresAttachment = false,
                    MaxDaysPerRequest = 5,
                    MinDaysAdvanceNotice = 7,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };
            context.LeaveTypes.AddRange(leaveTypes);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {leaveTypes.Count} leave types");
        }

        // 9. LEAVE BALANCES
        if (!context.LeaveBalances.Any())
        {
            var allUsers = context.Users.Where(u => u.IsActive).ToList();
            var year = DateTime.Now.Year;
            var leaveBalances = new List<LeaveBalance>();

            foreach (var user in allUsers)
            {
                leaveBalances.Add(new LeaveBalance
                {
                    UserId = user.Id,
                    Year = year,
                    VacationDaysTotal = 22m,
                    VacationDaysUsed = 5m,
                    VacationDaysPending = 3m,
                    VacationDaysPreviousYear = 4m,
                    VacationDaysPreviousYearUsed = 2m,
                    ROLHoursTotal = 72m,
                    ROLHoursUsed = 16m,
                    ROLHoursPending = 8m,
                    PermitHoursTotal = 40m,
                    PermitHoursUsed = 12m,
                    PermitHoursPending = 0m,
                    OvertimeHoursAccumulated = 8m,
                    OvertimeHoursUsed = 4m,
                    Notes = "Saldo iniziale anno " + year,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
            context.LeaveBalances.AddRange(leaveBalances);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {leaveBalances.Count} leave balances");
        }

        // 10. LEAVE REQUESTS
        if (!context.LeaveRequests.Any())
        {
            var employees = context.Users.Where(u => u.Role == "Employee").Take(5).ToList();
            var managers = context.Users.Where(u => u.Role == "Manager" || u.Role == "Admin").ToList();
            var ferieType = context.LeaveTypes.FirstOrDefault(lt => lt.Name == "Ferie");
            var rolType = context.LeaveTypes.FirstOrDefault(lt => lt.Name == "Permesso ROL");

            if (employees.Any() && ferieType != null)
            {
                var requests = new List<LeaveRequest>
                {
                    new LeaveRequest
                    {
                        UserId = employees[0].Id,
                        LeaveTypeId = ferieType.Id,
                        StartDate = DateTime.Now.AddDays(15),
                        EndDate = DateTime.Now.AddDays(19),
                        TotalDays = 5m,
                        TotalHours = 40m,
                        IsHalfDay = false,
                        Reason = "Ferie estive",
                        Status = "Pending",
                        RequestDate = DateTime.UtcNow.AddDays(-2),
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    },
                    new LeaveRequest
                    {
                        UserId = employees[1].Id,
                        LeaveTypeId = ferieType.Id,
                        StartDate = DateTime.Now.AddDays(-10),
                        EndDate = DateTime.Now.AddDays(-8),
                        TotalDays = 3m,
                        TotalHours = 24m,
                        IsHalfDay = false,
                        Reason = "Motivi familiari",
                        Status = "Approved",
                        ApprovedByUserId = managers.FirstOrDefault()?.Id,
                        ApprovedDate = DateTime.UtcNow.AddDays(-11),
                        RequestDate = DateTime.UtcNow.AddDays(-15),
                        CreatedAt = DateTime.UtcNow.AddDays(-15),
                        UpdatedAt = DateTime.UtcNow.AddDays(-11)
                    }
                };

                if (rolType != null && employees.Count > 2)
                {
                    requests.Add(new LeaveRequest
                    {
                        UserId = employees[2].Id,
                        LeaveTypeId = rolType.Id,
                        StartDate = DateTime.Now.AddDays(2),
                        EndDate = DateTime.Now.AddDays(2),
                        TotalDays = 1m,
                        TotalHours = 8m,
                        IsHalfDay = false,
                        Reason = "Permesso per visita medica",
                        Status = "Pending",
                        RequestDate = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }

                context.LeaveRequests.AddRange(requests);
                await context.SaveChangesAsync();
                logger.LogInformation($"Created {requests.Count} leave requests");
            }
        }

        // 11. PUBLIC HOLIDAYS
        if (!context.PublicHolidays.Any())
        {
            var year = DateTime.Now.Year;
            var holidays = new List<PublicHoliday>
            {
                new PublicHoliday { Name = "Capodanno", Date = new DateTime(year, 1, 1), Year = year, IsRecurring = true, RecurringMonth = 1, RecurringDay = 1, IsNational = true, Description = "Anno nuovo", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Epifania", Date = new DateTime(year, 1, 6), Year = year, IsRecurring = true, RecurringMonth = 1, RecurringDay = 6, IsNational = true, Description = "Befana", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Festa della Liberazione", Date = new DateTime(year, 4, 25), Year = year, IsRecurring = true, RecurringMonth = 4, RecurringDay = 25, IsNational = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Festa dei Lavoratori", Date = new DateTime(year, 5, 1), Year = year, IsRecurring = true, RecurringMonth = 5, RecurringDay = 1, IsNational = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Festa della Repubblica", Date = new DateTime(year, 6, 2), Year = year, IsRecurring = true, RecurringMonth = 6, RecurringDay = 2, IsNational = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Ferragosto", Date = new DateTime(year, 8, 15), Year = year, IsRecurring = true, RecurringMonth = 8, RecurringDay = 15, IsNational = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Tutti i Santi", Date = new DateTime(year, 11, 1), Year = year, IsRecurring = true, RecurringMonth = 11, RecurringDay = 1, IsNational = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Immacolata Concezione", Date = new DateTime(year, 12, 8), Year = year, IsRecurring = true, RecurringMonth = 12, RecurringDay = 8, IsNational = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Natale", Date = new DateTime(year, 12, 25), Year = year, IsRecurring = true, RecurringMonth = 12, RecurringDay = 25, IsNational = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new PublicHoliday { Name = "Santo Stefano", Date = new DateTime(year, 12, 26), Year = year, IsRecurring = true, RecurringMonth = 12, RecurringDay = 26, IsNational = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
            context.PublicHolidays.AddRange(holidays);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {holidays.Count} public holidays");
        }

        // 12. PROJECTS
        if (!context.Projects.Any())
        {
            var manager = context.Users.FirstOrDefault(u => u.Role == "Manager");
            var projects = new List<Project>
            {
                new Project
                {
                    Code = "PROJ-2025-001",
                    Name = "Implementazione Sistema ERP",
                    Description = "Migrazione al nuovo sistema ERP aziendale",
                    ClientName = "Interno",
                    StartDate = DateTime.Now.AddMonths(-3),
                    EndDate = DateTime.Now.AddMonths(3),
                    Status = "InProgress",
                    BudgetHours = 500m,
                    BudgetAmount = 50000m,
                    ActualHours = 320m,
                    ActualCost = 32000m,
                    ProjectManagerId = manager?.Id,
                    IsBillable = false,
                    Notes = "Progetto strategico priorità alta",
                    CreatedAt = DateTime.UtcNow.AddMonths(-3),
                    UpdatedAt = DateTime.UtcNow
                },
                new Project
                {
                    Code = "PROJ-2025-002",
                    Name = "Sviluppo App Mobile Cliente",
                    Description = "App iOS e Android per gestione ordini",
                    ClientName = "Acme Corp",
                    ClientContact = "john.doe@acmecorp.com",
                    StartDate = DateTime.Now.AddMonths(-2),
                    EndDate = DateTime.Now.AddMonths(2),
                    Status = "InProgress",
                    BudgetHours = 400m,
                    BudgetAmount = 60000m,
                    ActualHours = 180m,
                    ActualCost = 27000m,
                    ProjectManagerId = manager?.Id,
                    IsBillable = true,
                    HourlyRate = 150m,
                    Notes = "Cliente soddisfatto dei progressi",
                    CreatedAt = DateTime.UtcNow.AddMonths(-2),
                    UpdatedAt = DateTime.UtcNow
                },
                new Project
                {
                    Code = "PROJ-2024-015",
                    Name = "Aggiornamento Infrastruttura IT",
                    Description = "Upgrade server e networking",
                    ClientName = "Interno",
                    StartDate = DateTime.Now.AddMonths(-6),
                    EndDate = DateTime.Now.AddMonths(-1),
                    Status = "Completed",
                    BudgetHours = 200m,
                    BudgetAmount = 25000m,
                    ActualHours = 185m,
                    ActualCost = 23125m,
                    ProjectManagerId = manager?.Id,
                    IsBillable = false,
                    Notes = "Completato nei tempi previsti",
                    CreatedAt = DateTime.UtcNow.AddMonths(-6),
                    UpdatedAt = DateTime.UtcNow.AddMonths(-1)
                }
            };
            context.Projects.AddRange(projects);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {projects.Count} projects");

            // Project Assignments
            var employees = context.Users.Where(u => u.Role == "Employee").Take(4).ToList();
            var projectsList = context.Projects.ToList();

            if (employees.Any() && projectsList.Any())
            {
                var assignments = new List<ProjectAssignment>
                {
                    new ProjectAssignment { ProjectId = projectsList[0].Id, UserId = employees[0].Id, StartDate = DateTime.Now.AddMonths(-3), Role = "Developer", HourlyRate = 80m, AllocationPercentage = 80, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new ProjectAssignment { ProjectId = projectsList[0].Id, UserId = employees[1].Id, StartDate = DateTime.Now.AddMonths(-3), Role = "Analyst", HourlyRate = 70m, AllocationPercentage = 50, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                    new ProjectAssignment { ProjectId = projectsList[1].Id, UserId = employees[2].Id, StartDate = DateTime.Now.AddMonths(-2), Role = "Mobile Developer", HourlyRate = 90m, AllocationPercentage = 100, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
                };
                context.ProjectAssignments.AddRange(assignments);
                await context.SaveChangesAsync();
                logger.LogInformation($"Created {assignments.Count} project assignments");
            }
        }

        // 13. DOCUMENT CATEGORIES
        if (!context.DocumentCategories.Any())
        {
            var categories = new List<DocumentCategory>
            {
                new DocumentCategory
                {
                    Name = "Contratti",
                    Description = "Contratti di lavoro e documenti contrattuali",
                    Icon = "📄",
                    Color = "#3b82f6",
                    IsActive = true,
                    RequiresExpiry = true,
                    RequiresApproval = true,
                    IsConfidentialByDefault = true,
                    IsPersonalDataCategory = true,
                    DefaultRetentionYears = 10,
                    AllowedExtensions = ".pdf,.doc,.docx",
                    MaxFileSizeBytes = 10485760,
                    DisplayOrder = 1,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new DocumentCategory
                {
                    Name = "Certificati",
                    Description = "Certificati medici e altri certificati",
                    Icon = "🏥",
                    Color = "#10b981",
                    IsActive = true,
                    RequiresExpiry = true,
                    RequiresApproval = false,
                    IsConfidentialByDefault = true,
                    IsPersonalDataCategory = true,
                    DefaultRetentionYears = 5,
                    AllowedExtensions = ".pdf,.jpg,.png",
                    MaxFileSizeBytes = 5242880,
                    DisplayOrder = 2,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new DocumentCategory
                {
                    Name = "Formazione",
                    Description = "Attestati di formazione e corsi",
                    Icon = "🎓",
                    Color = "#f59e0b",
                    IsActive = true,
                    RequiresExpiry = true,
                    RequiresApproval = true,
                    IsConfidentialByDefault = false,
                    IsPersonalDataCategory = false,
                    DefaultRetentionYears = null,
                    AllowedExtensions = ".pdf",
                    MaxFileSizeBytes = 5242880,
                    DisplayOrder = 3,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new DocumentCategory
                {
                    Name = "Documenti Identità",
                    Description = "Carte d'identità, passaporti, permessi",
                    Icon = "🪪",
                    Color = "#ef4444",
                    IsActive = true,
                    RequiresExpiry = true,
                    RequiresApproval = true,
                    IsConfidentialByDefault = true,
                    IsPersonalDataCategory = true,
                    DefaultRetentionYears = 10,
                    AllowedExtensions = ".pdf,.jpg,.png",
                    MaxFileSizeBytes = 5242880,
                    DisplayOrder = 4,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };
            context.DocumentCategories.AddRange(categories);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {categories.Count} document categories");
        }

        // 14. SKILLS
        if (!context.Skills.Any())
        {
            var skills = new List<Skill>
            {
                new Skill { Name = "C# .NET", Description = "Sviluppo backend con C# e .NET", Category = "Technical", SubCategory = "Programming", Icon = "💻", Color = "#512bd4", RequiresCertification = false, IsVerifiable = true, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Name = "React", Description = "Sviluppo frontend con React", Category = "Technical", SubCategory = "Programming", Icon = "⚛️", Color = "#61dafb", RequiresCertification = false, IsVerifiable = true, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Name = "SQL Database", Description = "Gestione database relazionali", Category = "Technical", SubCategory = "Database", Icon = "🗄️", Color = "#00758f", RequiresCertification = false, IsVerifiable = true, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Name = "Leadership", Description = "Capacità di leadership e gestione team", Category = "Soft Skills", SubCategory = "Management", Icon = "👥", Color = "#8b5cf6", RequiresCertification = false, IsVerifiable = false, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Name = "Project Management", Description = "Gestione progetti secondo metodologie Agile/Scrum", Category = "Soft Skills", SubCategory = "Management", Icon = "📊", Color = "#f59e0b", RequiresCertification = true, IsVerifiable = true, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Name = "Sicurezza sul Lavoro", Description = "Normative sicurezza D.Lgs 81/08", Category = "Compliance", SubCategory = "Safety", Icon = "🦺", Color = "#ef4444", RequiresCertification = true, IsVerifiable = true, IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };
            context.Skills.AddRange(skills);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {skills.Count} skills");
        }

        // 15. COURSES
        if (!context.Courses.Any())
        {
            var admin = context.Users.FirstOrDefault(u => u.Role == "Admin");
            var courses = new List<Course>
            {
                new Course
                {
                    Code = "DEV-001",
                    Name = "C# Advanced Programming",
                    Description = "Corso avanzato di programmazione C# e .NET Core",
                    Category = "Technical",
                    Provider = "Microsoft Learning",
                    DeliveryMethod = "Online",
                    DurationHours = 40m,
                    MaxParticipants = 20,
                    IsRecurring = true,
                    RecurrenceMonths = 6,
                    CostPerParticipant = 500m,
                    Currency = "EUR",
                    IsMandatory = false,
                    TargetAudience = "Developers",
                    ProvidesCertification = true,
                    CertificateValidityMonths = 36,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedByUserId = admin?.Id ?? 1
                },
                new Course
                {
                    Code = "SAFE-001",
                    Name = "Formazione Sicurezza Base",
                    Description = "Corso base sicurezza sul lavoro D.Lgs 81/08",
                    Category = "Compliance",
                    Provider = "Safety Training SRL",
                    DeliveryMethod = "Classroom",
                    DurationHours = 8m,
                    MaxParticipants = 30,
                    IsRecurring = true,
                    RecurrenceMonths = 60,
                    CostPerParticipant = 150m,
                    Currency = "EUR",
                    Prerequisites = "Nessuno",
                    IsMandatory = true,
                    TargetAudience = "Tutti i dipendenti",
                    ProvidesCertification = true,
                    CertificateValidityMonths = 60,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedByUserId = admin?.Id ?? 1
                },
                new Course
                {
                    Code = "LEAD-001",
                    Name = "Leadership e Team Management",
                    Description = "Sviluppo competenze di leadership",
                    Category = "Soft Skills",
                    Provider = "Business School Italia",
                    DeliveryMethod = "Blended",
                    DurationHours = 24m,
                    MaxParticipants = 15,
                    IsRecurring = false,
                    CostPerParticipant = 800m,
                    Currency = "EUR",
                    IsMandatory = false,
                    TargetAudience = "Manager e Team Lead",
                    ProvidesCertification = true,
                    CertificateValidityMonths = null,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    CreatedByUserId = admin?.Id ?? 1
                }
            };
            context.Courses.AddRange(courses);
            await context.SaveChangesAsync();
            logger.LogInformation($"Created {courses.Count} courses");

            // Link skills to courses
            var skillsList = context.Skills.ToList();
            var coursesList = context.Courses.ToList();

            if (skillsList.Any() && coursesList.Any())
            {
                var courseSkills = new List<CourseSkill>
                {
                    new CourseSkill { CourseId = coursesList[0].Id, SkillId = skillsList[0].Id, TargetProficiencyLevel = "Advanced", DisplayOrder = 1 },
                    new CourseSkill { CourseId = coursesList[1].Id, SkillId = skillsList[5].Id, TargetProficiencyLevel = "Beginner", DisplayOrder = 1 },
                    new CourseSkill { CourseId = coursesList[2].Id, SkillId = skillsList[3].Id, TargetProficiencyLevel = "Intermediate", DisplayOrder = 1 },
                    new CourseSkill { CourseId = coursesList[2].Id, SkillId = skillsList[4].Id, TargetProficiencyLevel = "Intermediate", DisplayOrder = 2 }
                };
                context.CourseSkills.AddRange(courseSkills);
                await context.SaveChangesAsync();
                logger.LogInformation($"Created {courseSkills.Count} course-skill associations");
            }
        }

        // 16. TRAININGS
        if (!context.Trainings.Any())
        {
            var courses = context.Courses.ToList();
            var admin = context.Users.FirstOrDefault(u => u.Role == "Admin");

            if (courses.Any())
            {
                var trainings = new List<Training>
                {
                    new Training
                    {
                        CourseId = courses[0].Id,
                        Title = "C# Advanced Programming - Spring 2025",
                        Description = "Edizione primavera 2025",
                        StartDate = DateTime.Now.AddDays(30),
                        EndDate = DateTime.Now.AddDays(65),
                        Location = "Online",
                        OnlineLink = "https://teams.microsoft.com/training-csharp",
                        InstructorName = "Marco Ferri",
                        InstructorEmail = "m.ferri@microsoftlearning.com",
                        MaxParticipants = 20,
                        EnrolledCount = 8,
                        EnrollmentDeadline = DateTime.Now.AddDays(20),
                        Status = "Scheduled",
                        TotalCost = 4000m,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        CreatedByUserId = admin?.Id ?? 1
                    },
                    new Training
                    {
                        CourseId = courses[1].Id,
                        Title = "Sicurezza Base - Gennaio 2025",
                        Description = "Corso obbligatorio sicurezza",
                        StartDate = DateTime.Now.AddDays(10),
                        EndDate = DateTime.Now.AddDays(10),
                        Location = "Sede Milano - Sala Formazione",
                        InstructorName = "Ing. Roberto Mancini",
                        InstructorEmail = "r.mancini@safetytraining.it",
                        MaxParticipants = 30,
                        EnrolledCount = 25,
                        EnrollmentDeadline = DateTime.Now.AddDays(5),
                        Status = "Scheduled",
                        TotalCost = 3750m,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow,
                        CreatedByUserId = admin?.Id ?? 1
                    }
                };
                context.Trainings.AddRange(trainings);
                await context.SaveChangesAsync();
                logger.LogInformation($"Created {trainings.Count} trainings");

                // Training Participants
                var employees = context.Users.Where(u => u.Role == "Employee").Take(6).ToList();
                var trainingsList = context.Trainings.ToList();

                if (employees.Any() && trainingsList.Any())
                {
                    var participants = new List<TrainingParticipant>();
                    for (int i = 0; i < Math.Min(4, employees.Count); i++)
                    {
                        participants.Add(new TrainingParticipant
                        {
                            TrainingId = trainingsList[0].Id,
                            UserId = employees[i].Id,
                            EnrolledAt = DateTime.UtcNow.AddDays(-15),
                            EnrollmentStatus = "Enrolled",
                            IsAttended = false,
                            IsCompleted = false,
                            IsPassed = false,
                            CertificateIssued = false,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }

                    for (int i = 0; i < Math.Min(6, employees.Count); i++)
                    {
                        participants.Add(new TrainingParticipant
                        {
                            TrainingId = trainingsList[1].Id,
                            UserId = employees[i].Id,
                            EnrolledAt = DateTime.UtcNow.AddDays(-20),
                            EnrollmentStatus = "Enrolled",
                            IsAttended = false,
                            IsCompleted = false,
                            IsPassed = false,
                            CertificateIssued = false,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }

                    context.TrainingParticipants.AddRange(participants);
                    await context.SaveChangesAsync();
                    logger.LogInformation($"Created {participants.Count} training participants");
                }
            }
        }

        // 17. EMPLOYEE SKILLS
        if (!context.EmployeeSkills.Any())
        {
            var employees = context.Users.Where(u => u.Role == "Employee" || u.Role == "Manager").Take(5).ToList();
            var skills = context.Skills.ToList();

            if (employees.Any() && skills.Any())
            {
                var employeeSkills = new List<EmployeeSkill>();
                var random = new Random();

                foreach (var employee in employees)
                {
                    var randomSkills = skills.OrderBy(x => random.Next()).Take(random.Next(2, 4)).ToList();

                    foreach (var skill in randomSkills)
                    {
                        var proficiencyLevels = new[] { "Beginner", "Intermediate", "Advanced", "Expert" };
                        var proficiency = proficiencyLevels[random.Next(proficiencyLevels.Length)];
                        var score = proficiency switch
                        {
                            "Beginner" => random.Next(1, 4),
                            "Intermediate" => random.Next(4, 7),
                            "Advanced" => random.Next(7, 9),
                            "Expert" => random.Next(9, 11),
                            _ => 5
                        };

                        employeeSkills.Add(new EmployeeSkill
                        {
                            UserId = employee.Id,
                            SkillId = skill.Id,
                            ProficiencyLevel = proficiency,
                            ProficiencyScore = score,
                            AcquiredDate = DateTime.UtcNow.AddYears(-random.Next(1, 5)),
                            AcquisitionMethod = random.Next(2) == 0 ? "Training" : "Experience",
                            IsVerified = random.Next(2) == 0,
                            YearsOfExperience = random.Next(1, 10),
                            SelfRating = random.Next(6, 11),
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }
                }

                context.EmployeeSkills.AddRange(employeeSkills);
                await context.SaveChangesAsync();
                logger.LogInformation($"Created {employeeSkills.Count} employee skills");
            }
        }

        logger.LogInformation("Demo data seeding completed successfully!");
    }
}
