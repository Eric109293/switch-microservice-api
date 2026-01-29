using App.Infrastructure.Persistence;
using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace App.Infrastructure.Persistence;

public static class ApplicationDbContextInitializerExtensions
{
    public static async Task InitialiseDatabaseAsync(this object app)
    {
        Guard.Against.Null(app, nameof(app));

        // Use reflection to get services and scope
        var appType = app.GetType();
        var servicesProperty = appType.GetProperty("Services");
        if (servicesProperty == null) return;

        var services = servicesProperty.GetValue(app) as IServiceProvider;
        if (services == null) return;

        using var scope = services.CreateScope();

        var initializer = scope.ServiceProvider.GetRequiredService<DbContextInitializer>();

        await initializer.InitialiseAsync().ConfigureAwait(false);

        await initializer.SeedAsync().ConfigureAwait(false);
    }
}

public class DbContextInitializer
{
    private readonly ILogger<DbContextInitializer> _logger;
    private readonly AppDbContext _context;

    public DbContextInitializer(
        ILogger<DbContextInitializer> logger,
        AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            var hasPending = await _context.Database.GetPendingMigrationsAsync().ConfigureAwait(false);
            if (hasPending.Any())
            {
                await _context.Database.MigrateAsync().ConfigureAwait(true);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initializing the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync().ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    private async Task TrySeedAsync()
    {
        // Seed initial data if needed
        if (!await _context.Products.AnyAsync().ConfigureAwait(false))
        {
            var product1 = Domain.Products.Product.Create("Personal Loan", 5.5f);
            var product2 = Domain.Products.Product.Create("Home Loan", 3.5f);
            var product3 = Domain.Products.Product.Create("Car Loan", 4.5f);

            _context.Products.Add(product1);
            _context.Products.Add(product2);
            _context.Products.Add(product3);

            await _context.SaveChangesAsync().ConfigureAwait(false);
        }

        if (!await _context.Customers.AnyAsync().ConfigureAwait(false))
        {
            var customer1 = Domain.Customers.Customer.Create(
                "Long Term",
                "Mr.",
                "John",
                "Doe",
                new DateTime(1990, 1, 1),
                "1234567890",
                "john.doe@example.com",
                50000m);

            var customer2 = Domain.Customers.Customer.Create(
                "Short Term",
                "Ms.",
                "Jane",
                "Smith",
                new DateTime(1985, 5, 15),
                "0987654321",
                "jane.smith@example.com",
                75000m);

            _context.Customers.Add(customer1);
            _context.Customers.Add(customer2);

            await _context.SaveChangesAsync().ConfigureAwait(false);
        }
    }
}
