using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using MuzoCRM.Domain.Models;
using MuzoCRM.Infrastructure;
using MuzoCRM.WebApi;

using Newtonsoft.Json.Converters;
using Microsoft.OpenApi.Models;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.WebApi.Endpoints;
using MuzoCRM.WebApi.HostedService;
using PowerUp.Shared.Hash;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services
    .AddControllers()
    .AddNewtonsoftJson(options =>
        options.SerializerSettings.Converters.Add(new StringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введи JWT токен: Bearer {token}"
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

builder.Services.AddHostedService<ApiHealthHostedService>();


var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(MyAllowSpecificOrigins, policy =>
            policy.WithOrigins(
                    "https://sashko123321.github.io",
                    "http://localhost:5173"
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
    );
});


builder.Services
    .AddMuzoCrmApi(builder.Configuration)
    .AddAuthentication(builder.Configuration);





var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStatisticsEndpoints();
app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins); 
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<ActiveUserMiddleware>();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
    var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();

    foreach (var migration in db.Database.GetPendingMigrations())
    {
        Console.WriteLine($"Applying {migration}...");
    }
    await db.Database.MigrateAsync();

    var admins = await userRepository.GetAllAdmins();
    if (admins.Count == 0)
    {
        var passwordHasher = new PasswordHasher<User>();
        var adminUser = new User
        {
            FirstName = "Admin",
            LastName = "System",
            PhoneNumber = "0000_0000",
            Role = RoleType.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        adminUser.PasswordHash = HasherUtil.HashPassword("admin123");

        userRepository.Add(adminUser);
        await db.SaveChangesAsync();

        Console.WriteLine("===== ADMIN CREATED =====");
        Console.WriteLine($"Login: {adminUser.PhoneNumber}");
        Console.WriteLine($"Password: admin123");
        Console.WriteLine("=========================");
    }
    else
    {
        Console.WriteLine("===== ADMIN ALREADY EXISTS =====");
    }
}


app.Run();
