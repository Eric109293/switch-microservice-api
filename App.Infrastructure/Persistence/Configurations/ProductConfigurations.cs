using App.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Persistence.Configurations;

public class ProductConfigurations : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");

        builder.HasKey(x => x.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.Name)
            .IsRequired()
            .HasMaxLength(255);

        builder.Property(m => m.InterestRate)
            .IsRequired()
            .HasColumnType("float");

        builder.Property(m => m.Created)
            .IsRequired();

        builder.Property(m => m.CreatedBy)
            .HasMaxLength(255);

        builder.Property(m => m.LastModified)
            .IsRequired();

        builder.Property(m => m.LastModifiedBy)
            .HasMaxLength(255);

        builder.Property(m => m.RowVersion)
            .IsRowVersion()
            .IsConcurrencyToken();
    }
}
