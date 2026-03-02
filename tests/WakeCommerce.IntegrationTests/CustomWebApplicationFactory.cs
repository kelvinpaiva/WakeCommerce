using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WakeCommerce.Domain.Entities;
using WakeCommerce.Infrastructure.Data;

namespace WakeCommerce.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = "TestDb_" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));

            if (descriptor != null)
                services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });

        builder.UseEnvironment("Testing");
    }

    public void SeedData()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.EnsureCreated();

        if (!db.Products.Any())
        {
            db.Products.AddRange(
                Product.Create("Notebook Gamer", 15, 4599.90m),
                Product.Create("Mouse Wireless", 50, 149.90m),
                Product.Create("Teclado Mecanico", 30, 349.90m),
                Product.Create("Monitor 27 4K", 10, 2199.90m),
                Product.Create("Headset Bluetooth", 40, 299.90m)
            );
            db.SaveChanges();
        }
    }
}
