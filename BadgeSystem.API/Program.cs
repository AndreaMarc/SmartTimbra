using System.Text;
using BadgeSystem.API.Data;
using BadgeSystem.API.Middleware;
using BadgeSystem.API.Services;
using BadgeSystem.API.Utils;
using BadgeSystem.API.Jobs;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Hangfire;
using Hangfire.MySql;

var builder = WebApplication.CreateBuilder(args);

// Configurazione Serilog per logging
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

// Configurazione Database MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Configurazione Hangfire
builder.Services.AddHangfire(config => config
    .SetDataCompatibilityLevel(Hangfire.CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseStorage(new Hangfire.MySql.MySqlStorage(
        connectionString,
        new Hangfire.MySql.MySqlStorageOptions
        {
            TablesPrefix = "Hangfire"
        })));

builder.Services.AddHangfireServer();

// Configurazione JWT Authentication
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Configurazione CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? new[] { "http://localhost:5173" };
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Registrazione Servizi
builder.Services.AddScoped<JwtHelper>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<TimeEntryService>();
builder.Services.AddScoped<StatisticsService>();
builder.Services.AddScoped<BadgeService>();

// HR Module Services
builder.Services.AddScoped<HRSettingsService>();
builder.Services.AddScoped<WorkScheduleService>();
builder.Services.AddScoped<SiteService>();
builder.Services.AddScoped<EmployeeGroupService>();
builder.Services.AddScoped<VehicleService>();
builder.Services.AddScoped<OvertimeCalculationService>();
builder.Services.AddScoped<WorkloadAnalysisService>();

// PPE and Certification Services
builder.Services.AddScoped<PPEService>();
builder.Services.AddScoped<CertificationService>();

// PPE Advanced Services
builder.Services.AddScoped<PPERequestService>();
builder.Services.AddScoped<UserSizeService>();
builder.Services.AddScoped<PPEInventoryService>();
builder.Services.AddScoped<PPENotificationService>();
builder.Services.AddScoped<EmailNotificationService>();
builder.Services.AddScoped<PPEImportService>();

// Background Jobs
builder.Services.AddScoped<PPEExpiryNotificationJob>();
builder.Services.AddScoped<PPEInventoryAlertJob>();

// Leave and Project Services
builder.Services.AddScoped<LeaveService>();
builder.Services.AddScoped<ProjectService>();

// Report and BI Services
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<ExportService>();

// Document Management Services
builder.Services.AddScoped<DocumentService>();

// Training and Skills Services
builder.Services.AddScoped<TrainingService>();

// Aggiungi Controllers
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Configurazione Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Badge System API",
        Version = "v1",
        Description = "API per il sistema di rilevazione presenze dipendenti"
    });

    // Configurazione JWT per Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Configurazione pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Badge System API V1");
        c.RoutePrefix = string.Empty; // Swagger alla root
    });
}

app.UseSerilogRequestLogging();

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthentication();

// Custom JWT Middleware
app.UseMiddleware<JwtMiddleware>();

app.UseAuthorization();

// Hangfire Dashboard (solo Admin)
app.UseHangfireDashboard("/hangfire", new Hangfire.DashboardOptions
{
    Authorization = new[] { new BadgeSystem.API.Jobs.HangfireAuthorizationFilter() }
});

// Schedule recurring jobs
Hangfire.RecurringJob.AddOrUpdate<BadgeSystem.API.Jobs.PPEExpiryNotificationJob>(
    "check-ppe-expiry",
    job => job.CheckAndNotifyExpiringPPE(),
    Hangfire.Cron.Daily(9)); // Ogni giorno alle 9:00

Hangfire.RecurringJob.AddOrUpdate<BadgeSystem.API.Jobs.PPEInventoryAlertJob>(
    "check-inventory-alerts",
    job => job.CheckInventoryLevels(),
    Hangfire.Cron.Daily(10)); // Ogni giorno alle 10:00

app.MapControllers();

// Inizializzazione database con dati di test
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();

        // Applica migration automaticamente
        context.Database.Migrate();

        // Seed dati iniziali se il database è vuoto
        if (!context.Users.Any())
        {
            Log.Information("Seeding initial data...");

            // Crea admin
            var admin = new BadgeSystem.API.Models.Entities.User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Email = "admin@badgesystem.com",
                FirstName = "Admin",
                LastName = "System",
                BadgeCode = BadgeHelper.GenerateBadgeCode(),
                Role = "Admin",
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Users.Add(admin);

            // Crea reparto di esempio
            var dept = new BadgeSystem.API.Models.Entities.Department
            {
                Name = "IT Department",
                Description = "Information Technology",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Departments.Add(dept);
            context.SaveChanges();

            // Crea manager
            var manager = new BadgeSystem.API.Models.Entities.User
            {
                Username = "manager",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("manager123"),
                Email = "manager@badgesystem.com",
                FirstName = "Mario",
                LastName = "Rossi",
                BadgeCode = BadgeHelper.GenerateBadgeCode(),
                Role = "Manager",
                DepartmentId = dept.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Users.Add(manager);
            context.SaveChanges();

            // Assegna manager al reparto
            dept.ManagerId = manager.Id;

            // Crea dipendente
            var employee = new BadgeSystem.API.Models.Entities.User
            {
                Username = "employee",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("employee123"),
                Email = "employee@badgesystem.com",
                FirstName = "Luca",
                LastName = "Bianchi",
                BadgeCode = BadgeHelper.GenerateBadgeCode(),
                Role = "Employee",
                DepartmentId = dept.Id,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            context.Users.Add(employee);

            context.SaveChanges();

            Log.Information("Initial data seeded successfully!");
            Log.Information("Admin credentials - Username: admin, Password: admin123");
            Log.Information("Manager credentials - Username: manager, Password: manager123");
            Log.Information("Employee credentials - Username: employee, Password: employee123");
        }

        // Seed demo data for HR modules
        var logger = services.GetRequiredService<ILogger<Program>>();
        await DemoDataSeeder.SeedDemoData(context, logger);
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while seeding the database");
    }
}

Log.Information("Badge System API started successfully!");

app.Run();
