using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Storage;
using MuzoCRM.Storage.Repositories;
using MuzoCRM.Telegram.Extensions;
using MuzoCRM.WebApi;
using MuzoCRM.WebApi.Middleware;
using MuzoCRM.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);


// ------------------- 🔐 PASSWORD HASH TEST -------------------
//var passwordHasher = new PasswordHasher<object>();

//var plainPassword = "admin123"; // ТЕСТОВИЙ пароль
//var hashedPassword = passwordHasher.HashPassword(null!, plainPassword);

//Console.WriteLine("===== PASSWORD HASH (ADMIN) =====");
//Console.WriteLine($"Password: {plainPassword}");
//Console.WriteLine($"Hash: {hashedPassword}");
//Console.WriteLine("================================");

// ------------------- 1️⃣ CORS -------------------
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(MyAllowSpecificOrigins,
        policy =>
        {
            policy.WithOrigins("https://sashko123321.github.io")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// ------------------- 2️⃣ Swagger -------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Введи JWT токен: Bearer {token}"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});


// ------------------- 3️⃣ Configuration -------------------
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();

// ------------------- 4️⃣ DbContext -------------------
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MuzoCRM")));


// ------------------- 5️⃣ Dependency Injection -------------------
builder.Services.AddScoped<ICargoRepository, CargoRepository>();
builder.Services.AddScoped<ICarrierRepository, CarrierRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();

builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<CargoService>();
builder.Services.AddScoped<CarrierService>();
builder.Services.AddScoped<StatisticsService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ClientService>();

builder.Services.AddMuzoTelegram(builder.Configuration);


// ------------------- 6️⃣ JWT Authentication -------------------
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
    };
});

// ------------------- 7️⃣ Controllers -------------------
builder.Services.AddControllers().AddJsonOptions(opts =>
{
    opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});;

var app = builder.Build();

// ------------------- Middleware -------------------
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();

using var serviceScope = app.Services.CreateScope();
using var dbContext = serviceScope.ServiceProvider.GetService<DataContext>();

// Применяем миграции
dbContext?.Database.Migrate();

// ======== Автоматичне створення Адміна ========
if (dbContext != null)
{
    var adminExists = dbContext.Users.Any(u => u.Role == RoleType.Admin);

    if (!adminExists)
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

        // Хешуємо пароль
        adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "admin123");

        dbContext.Users.Add(adminUser);
        dbContext.SaveChanges();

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

//}

app.UseExceptionHandler("/Error");
app.UseHttpsRedirection();
app.UseCors(MyAllowSpecificOrigins);

app.UseAuthentication();
app.UseMiddleware<ActiveUserMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();
