using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddApplicationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Application",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Timestamp = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    City = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Barangay = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ReferredBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SecondaryMobileNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    InstallationAddress = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Landmark = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DesiredPlan = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ProofOfBilling = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    GovernmentValidId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SecondGovernmentValidId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    HouseFrontPicture = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TermsAndConditionsAgreement = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FirstNearestLandmark = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SecondNearestLandmark = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ApplicablePromo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DocumentPicture = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ReferrersAccountNumber = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ApplyingFor = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    VisitBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    VisitWith = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    VisitWithOther = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ModifiedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ModifiedDate = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RowVersion = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Application", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Application");
        }
    }
}
