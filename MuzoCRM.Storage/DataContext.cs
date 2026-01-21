using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using MuzoCRM_server_DAL.Entities;
using MuzoCRM.Domain.Models;

namespace MuzoCRM.Storage;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options)
        : base(options)
    {
    }

    public DbSet<Cargo> Cargos { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Carrier> Carriers { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;
    public DbSet<OrderPayment> OrderPayment { get; set; } = null!;
    public DbSet<Client> Clients { get; set; } = null!; // додано DbSet для Client

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        /* =======================
           Client
        ======================= */
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(c => c.Description)
                .HasMaxLength(1000);

            entity.Property(c => c.Status)
                .IsRequired();

            entity.Property(c => c.Type)
                .IsRequired();

            entity.Property(c => c.Email)
                .HasMaxLength(100);

            entity.Property(c => c.Phone)
                .HasMaxLength(30);

            entity.Property(c => c.CreatedAt)
                .IsRequired();

            entity.Property(c => c.UpdatedAt)
                .IsRequired();

            // Один клієнт має багато вантажів
            entity.HasMany(c => c.Cargos)
                  .WithOne(cargo => cargo.Client)
                  .HasForeignKey(cargo => cargo.ClientId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        /* =======================
           Cargo
        ======================= */
        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(c => c.Dimensions)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.FromLocation)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(c => c.ToLocation)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(c => c.Price)
                .HasColumnType("decimal(18,2)");

            entity.Property(c => c.IsActive)
                .HasDefaultValue(true);

            entity.Property(c => c.TelegramMessageId)
                .IsRequired(false);

            // Cargo -> Client (N:1)
            entity.HasOne(c => c.Client)
                  .WithMany(c => c.Cargos)
                  .HasForeignKey(c => c.ClientId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Cargo -> Order (N:1, optional)
            entity.HasOne(c => c.Order)
                  .WithMany(o => o.Cargos)
                  .HasForeignKey(c => c.OrderId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        /* =======================
           Order
        ======================= */
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.Status)
                .IsRequired();
            
            entity.Property(o => o.CommissionFor)
                .IsRequired();

            entity.Property(o => o.Percentage)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            // Order -> User (N:1)
            entity.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order -> Carrier (N:1)
            entity.HasOne(o => o.Carrier)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CarrierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order -> OrderPayment (1:1)
            entity.HasOne(o => o.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey<OrderPayment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        /* =======================
           OrderPayment
        ======================= */
        modelBuilder.Entity<OrderPayment>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Percentage)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            entity.Property(p => p.Status)
                .IsRequired();
        });

        /* =======================
           Carrier
        ======================= */
        modelBuilder.Entity<Carrier>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(c => c.PhoneNumber)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(c => c.Telegram)
                .HasMaxLength(100);

            entity.Property(c => c.VehicleType)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.IsActive)
                .HasDefaultValue(true);

            entity.Ignore(c => c.FilesBase64);

            var regionsConverter = new ValueConverter<List<DirectionForward>, string>(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => string.IsNullOrEmpty(v)
                    ? new List<DirectionForward>()
                    : JsonSerializer.Deserialize<List<DirectionForward>>(v, (JsonSerializerOptions?)null)!
            );

            entity.Property(c => c.Regions)
                .HasConversion(regionsConverter)
                .HasColumnName("Regions")
                .HasColumnType("nvarchar(max)");
        });

        /* =======================
           User
        ======================= */
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.Property(u => u.PhoneNumber)
                .IsRequired()
                .HasMaxLength(30);

            entity.Property(u => u.Role)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(u => u.IsActive)
                .HasDefaultValue(true);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(rt => rt.Id);

            entity.HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
