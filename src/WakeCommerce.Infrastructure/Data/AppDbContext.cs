using Microsoft.EntityFrameworkCore;
using WakeCommerce.Domain.Entities;

namespace WakeCommerce.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Value).HasColumnType("decimal(18,2)");
            entity.HasQueryFilter(p => !p.IsDeleted);

            entity.HasData(
                new { Id = 1, Name = "Notebook Gamer", Stock = 15, Value = 4599.90m, IsDeleted = false, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
                new { Id = 2, Name = "Mouse Wireless", Stock = 50, Value = 149.90m, IsDeleted = false, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
                new { Id = 3, Name = "Teclado Mecanico", Stock = 30, Value = 349.90m, IsDeleted = false, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
                new { Id = 4, Name = "Monitor 27 4K", Stock = 10, Value = 2199.90m, IsDeleted = false, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null },
                new { Id = 5, Name = "Headset Bluetooth", Stock = 40, Value = 299.90m, IsDeleted = false, CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc), UpdatedAt = (DateTime?)null }
            );
        });
    }
}
