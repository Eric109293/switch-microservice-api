using Microsoft.EntityFrameworkCore;
using AppEntity = App.Domain.Applications.Application;
using BillingDetailsEntity = App.Domain.BillingDetails.BillingDetails;

namespace App.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<AppEntity> Applications { get; set; } = null!;
    public DbSet<BillingDetailsEntity> BillingDetails { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
