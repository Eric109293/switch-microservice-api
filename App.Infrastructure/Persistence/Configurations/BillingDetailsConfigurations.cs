using App.Domain.BillingDetails;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Infrastructure.Persistence.Configurations;

public class BillingDetailsConfigurations : IEntityTypeConfiguration<BillingDetails>
{
    public void Configure(EntityTypeBuilder<BillingDetails> builder)
    {
        builder.ToTable("BILLING_DETAILS");

        builder.HasKey(x => x.Id);

        builder.Property(m => m.Id)
            .HasColumnName("ID")
            .ValueGeneratedOnAdd();

        builder.Property(m => m.AccountNo)
            .HasColumnName("ACCOUNTNO");

        builder.Property(m => m.DateInstalled)
            .HasColumnName("DATEINSTALLED")
            .HasColumnType("datetime");

        builder.Property(m => m.FullName)
            .HasColumnName("FULLNAME")
            .HasMaxLength(500);

        builder.Property(m => m.ContactNumber)
            .HasColumnName("CONTACTNUMBER")
            .HasMaxLength(50);

        builder.Property(m => m.EmailAddress)
            .HasColumnName("EMAIL_ADDRESS")
            .HasMaxLength(200);

        builder.Property(m => m.Address)
            .HasColumnName("ADDRESS")
            .HasMaxLength(1000);

        builder.Property(m => m.Location)
            .HasColumnName("LOCATION")
            .HasMaxLength(1000);

        builder.Property(m => m.Plan)
            .HasColumnName("PLAN")
            .HasMaxLength(200);

        builder.Property(m => m.Provider)
            .HasColumnName("PROVIDER")
            .HasMaxLength(100);

        builder.Property(m => m.AccountBalance)
            .HasColumnName("ACCOUNTBALANCE")
            .HasColumnType("decimal(8,2)");

        builder.Property(m => m.BalanceUpdateDate)
            .HasColumnName("BALANCEUPDATEDATE")
            .HasColumnType("datetime");

        builder.Property(m => m.Username)
            .HasColumnName("USERNAME")
            .HasMaxLength(200);

        builder.Property(m => m.ConnectionType)
            .HasColumnName("CONNECTIONTYPE")
            .HasMaxLength(200);

        builder.Property(m => m.RouterModemSn)
            .HasColumnName("ROUTER/MODEMSN")
            .HasMaxLength(200);

        builder.Property(m => m.Ip)
            .HasColumnName("IP")
            .HasMaxLength(50);

        builder.Property(m => m.Lcp)
            .HasColumnName("LCP")
            .HasMaxLength(200);

        builder.Property(m => m.Nap)
            .HasColumnName("NAP")
            .HasMaxLength(100);

        builder.Property(m => m.Port)
            .HasColumnName("PORT")
            .HasMaxLength(50);

        builder.Property(m => m.Vlan)
            .HasColumnName("VLAN")
            .HasMaxLength(50);

        builder.Property(m => m.LcpNap)
            .HasColumnName("LCPNAP")
            .HasMaxLength(100);

        builder.Property(m => m.Status)
            .HasColumnName("STATUS")
            .HasMaxLength(50);

        builder.Property(m => m.Group)
            .HasColumnName("GROUP")
            .HasMaxLength(100);

        builder.Property(m => m.SplynxId)
            .HasColumnName("SPLYNX_ID");

        builder.Property(m => m.MikrotikId)
            .HasColumnName("MIKROTIK_ID");

        builder.Property(m => m.ModifiedBy)
            .HasColumnName("MODIFIEDBY")
            .HasMaxLength(500);

        builder.Property(m => m.ModifiedDate)
            .HasColumnName("MODIFIEDDATE")
            .HasColumnType("datetime");

        builder.Property(m => m.UserEmail)
            .HasColumnName("USEREMAIL")
            .HasMaxLength(200);

        builder.Property(m => m.BillingDay)
            .HasColumnName("BILLINGDAY");

        builder.Property(m => m.BillingStatus)
            .HasColumnName("BILLINGSTATUS")
            .HasMaxLength(50);

        builder.Property(m => m.DeliveryStatus)
            .HasColumnName("DELIVERYSTATUS")
            .HasMaxLength(50);

        builder.Property(m => m.RouterModel)
            .HasColumnName("ROUTERMODEL")
            .HasMaxLength(100);

        builder.Property(m => m.Barangay)
            .HasColumnName("BARANGAY")
            .HasMaxLength(300);

        builder.Property(m => m.City)
            .HasColumnName("CITY")
            .HasMaxLength(300);

        builder.Property(m => m.Region)
            .HasColumnName("REGION")
            .HasMaxLength(300);

        builder.Property(m => m.LcpNapPort)
            .HasColumnName("LCPNAPPORT")
            .HasMaxLength(100);

        builder.Property(m => m.UsageType)
            .HasColumnName("USAGETYPE")
            .HasMaxLength(100);

        builder.Property(m => m.Renter)
            .HasColumnName("RENTER")
            .HasMaxLength(200);

        builder.Property(m => m.Attachment1)
            .HasColumnName("ATTACHMENT1")
            .HasMaxLength(1000);

        builder.Property(m => m.Attachment2)
            .HasColumnName("ATTACHMENT2")
            .HasMaxLength(1000);

        builder.Property(m => m.Attachment3)
            .HasColumnName("ATTACHMENT3")
            .HasMaxLength(1000);

        builder.Property(m => m.ReferredBy)
            .HasColumnName("REFERREDBY")
            .HasMaxLength(200);

        builder.Property(m => m.SecondContactNumber)
            .HasColumnName("SECONDCONTACTNUMBER")
            .HasMaxLength(50);

        builder.Property(m => m.AddressCoordinates)
            .HasColumnName("ADDRESSCOORDINATES")
            .HasMaxLength(200);

        builder.Property(m => m.ReferrersAccountNumber)
            .HasColumnName("REFERRERSACCOUNTNUMBER")
            .HasMaxLength(100);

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

        builder.Property(m => m.RowVersion)
            .IsRowVersion();
    }
}
