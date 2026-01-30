using App.Domain.Customers;
using App.Domain.Products;
using Microsoft.EntityFrameworkCore;
using AppEntity = App.Domain.Applications.Application;
using BillingDetailsEntity = App.Domain.BillingDetails.BillingDetails;

namespace App.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Customer> Customers { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<AppEntity> Applications { get; set; } = null!;
    public DbSet<BillingDetailsEntity> BillingDetails { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
