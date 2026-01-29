using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AppEntity = App.Domain.Applications.Application;

namespace App.Infrastructure.Persistence.Configurations;

public class ApplicationConfigurations : IEntityTypeConfiguration<AppEntity>
{
    public void Configure(EntityTypeBuilder<AppEntity> builder)
    {
        builder.ToTable("Application");

        builder.HasKey(x => x.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.Timestamp)
            .HasMaxLength(255);

        builder.Property(m => m.EmailAddress)
            .HasMaxLength(255);

        builder.Property(m => m.Region)
            .HasMaxLength(255);

        builder.Property(m => m.City)
            .HasMaxLength(255);

        builder.Property(m => m.Barangay)
            .HasMaxLength(255);

        builder.Property(m => m.ReferredBy)
            .HasMaxLength(255);

        builder.Property(m => m.FirstName)
            .HasMaxLength(255);

        builder.Property(m => m.MiddleName)
            .HasMaxLength(255);

        builder.Property(m => m.LastName)
            .HasMaxLength(255);

        builder.Property(m => m.MobileNumber)
            .HasMaxLength(255);

        builder.Property(m => m.SecondaryMobileNumber)
            .HasMaxLength(255);

        builder.Property(m => m.InstallationAddress)
            .HasMaxLength(255);

        builder.Property(m => m.Landmark)
            .HasMaxLength(255);

        builder.Property(m => m.DesiredPlan)
            .HasMaxLength(255);

        builder.Property(m => m.ProofOfBilling)
            .HasMaxLength(255);

        builder.Property(m => m.GovernmentValidId)
            .HasMaxLength(255);

        builder.Property(m => m.SecondGovernmentValidId)
            .HasMaxLength(255);

        builder.Property(m => m.HouseFrontPicture)
            .HasMaxLength(255);

        builder.Property(m => m.TermsAndConditionsAgreement)
            .HasMaxLength(255);

        builder.Property(m => m.FirstNearestLandmark)
            .HasMaxLength(255);

        builder.Property(m => m.SecondNearestLandmark)
            .HasMaxLength(255);

        builder.Property(m => m.ApplicablePromo)
            .HasMaxLength(255);

        builder.Property(m => m.DocumentPicture)
            .HasMaxLength(255);

        builder.Property(m => m.ReferrersAccountNumber)
            .HasMaxLength(255);

        builder.Property(m => m.ApplyingFor)
            .HasMaxLength(255);

        builder.Property(m => m.Status)
            .HasMaxLength(255);

        builder.Property(m => m.VisitBy)
            .HasMaxLength(255);

        builder.Property(m => m.VisitWith)
            .HasMaxLength(255);

        builder.Property(m => m.VisitWithOther)
            .HasMaxLength(255);

        builder.Property(m => m.Remarks)
            .HasMaxLength(255);

        builder.Property(m => m.ModifiedBy)
            .HasMaxLength(255);

        builder.Property(m => m.ModifiedDate)
            .HasMaxLength(255);

        builder.Property(m => m.UserEmail)
            .HasMaxLength(255);

        builder.Property(m => m.Created)
            .IsRequired()
            .HasColumnType("datetimeoffset");

        builder.Property(m => m.CreatedBy)
            .HasMaxLength(255);

        builder.Property(m => m.LastModified)
            .IsRequired()
            .HasColumnType("datetimeoffset");

        builder.Property(m => m.LastModifiedBy)
            .HasMaxLength(255);
    }
}
