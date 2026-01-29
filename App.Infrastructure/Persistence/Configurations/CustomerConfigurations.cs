using App.Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Persistence.Configurations;

public class CustomerConfigurations : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(x => x.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.Term)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Title)
            .IsRequired()
            .HasMaxLength(225);

        builder.Property(m => m.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.DateOfBirth)
            .IsRequired()
            .HasColumnType("datetime");

        builder.Property(m => m.Mobile)
            .IsRequired()
            .HasMaxLength(225);

        builder.Property(m => m.Email)
            .IsRequired()
            .HasMaxLength(225);

        builder.Property(m => m.AmountRequired)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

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
