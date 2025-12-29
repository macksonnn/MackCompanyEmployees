using System.Text;
using System.Text.Json.Serialization;
using Company.Employees.Api.Middlewares;
using Company.Employees.Application.Interfaces;
using Company.Employees.Application.UseCases;
using Company.Employees.Domain.Entities;
using Company.Employees.Domain.Enums;
using Company.Employees.Domain.ValueObjects;
using Company.Employees.Infrastructure;
using Company.Employees.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Serialize enums as strings instead of numbers
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();

// Swagger
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Company Employees API",
        Version = "v1",
        Description = "API para gerenciamento de funcionários"
    });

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

// JWT Authentication
var secretKey = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException("JWT SecretKey not configured.");

var key = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "Company.Employees",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "Company.Employees",
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("DirectorOnly", policy => policy.RequireRole(RoleLevel.Director.ToString()));
    options.AddPolicy("LeaderOrAbove", policy => policy.RequireRole(
        RoleLevel.Leader.ToString(), 
        RoleLevel.Director.ToString()));
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Application Use Cases
builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<CreateEmployeeUseCase>();
builder.Services.AddScoped<UpdateEmployeeUseCase>();
builder.Services.AddScoped<GetEmployeesUseCase>();
builder.Services.AddScoped<DeleteEmployeeUseCase>();

var app = builder.Build();

// Apply migrations
await ApplyMigrationsAsync(app);

// Seed initial user
await SeedInitialUserAsync(app);

async Task ApplyMigrationsAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var context = services.GetRequiredService<ApplicationDbContext>();

    var maxRetries = 10;
    var delay = TimeSpan.FromSeconds(5);

    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            logger.LogInformation("Attempting to apply database migrations... (Attempt {Attempt}/{MaxRetries})", i + 1, maxRetries);
            await context.Database.MigrateAsync();
            logger.LogInformation("Database migrations applied successfully.");
            break;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to apply migrations. Retrying in {Delay} seconds...", delay.TotalSeconds);
            if (i == maxRetries - 1)
            {
                logger.LogError(ex, "Failed to apply migrations after {MaxRetries} attempts.", maxRetries);
                throw;
            }
            await Task.Delay(delay);
        }
    }
}

async Task SeedInitialUserAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();
    var employeeRepository = services.GetRequiredService<IEmployeeRepository>();

    try
    {
        const string initialUserEmail = "admin@company.com";
        var existingUser = await employeeRepository.GetByEmailAsync(initialUserEmail);

        if (existingUser == null)
        {
            logger.LogInformation("Creating initial admin user...");
            
            var documentNumber = DocumentNumber.Create("00000000000");
            var passwordHash = "$2y$10$lFFsen3lWllRfyJIsbPoiemSVPZqk8EwaEkl7H/GKaI6AlqtD.Maq"; // Hash BCrypt para "Ch@lleng3"
            
            var adminUser = new Employee(
                Guid.NewGuid(),
                "Admin",
                "Director",
                initialUserEmail,
                documentNumber,
                new DateTime(1990, 1, 1),
                passwordHash,
                RoleLevel.Director,
                null);

            await employeeRepository.CreateAsync(adminUser);
            logger.LogInformation("Initial admin user created successfully. Email: {Email}, Password: Ch@lleng3", initialUserEmail);
        }
        else
        {
            logger.LogInformation("Initial admin user already exists. Skipping seed.");
        }
    }
    catch (Exception ex)
    {
        logger.LogWarning(ex, "Failed to seed initial user. This is not critical and the application will continue.");
    }
}

// Configure the HTTP request pipeline
// Swagger sempre habilitado para facilitar testes
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Company Employees API v1");
    c.RoutePrefix = "swagger";
});

app.UseSerilogRequestLogging();

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

// Global error handler middleware
app.UseMiddleware<ErrorHandlingMiddleware>();

app.MapControllers();

app.Run();

