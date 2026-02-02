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
        await Task.CompletedTask;
    }
}
