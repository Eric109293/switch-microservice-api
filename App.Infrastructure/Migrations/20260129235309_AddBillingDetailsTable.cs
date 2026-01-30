using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddBillingDetailsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BILLING_DETAILS",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ACCOUNTNO = table.Column<long>(type: "bigint", nullable: true),
                    DATEINSTALLED = table.Column<DateTime>(type: "datetime", nullable: true),
                    FULLNAME = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CONTACTNUMBER = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EMAIL_ADDRESS = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ADDRESS = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    LOCATION = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    PLAN = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PROVIDER = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ACCOUNTBALANCE = table.Column<decimal>(type: "decimal(8,2)", nullable: true),
                    BALANCEUPDATEDATE = table.Column<DateTime>(type: "datetime", nullable: true),
                    USERNAME = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CONNECTIONTYPE = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ROUTERMODEMSN = table.Column<string>(name: "ROUTER/MODEMSN", type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LCP = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    NAP = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PORT = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VLAN = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LCPNAP = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    STATUS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GROUP = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SPLYNX_ID = table.Column<long>(type: "bigint", nullable: true),
                    MIKROTIK_ID = table.Column<long>(type: "bigint", nullable: true),
                    MODIFIEDBY = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MODIFIEDDATE = table.Column<DateTime>(type: "datetime", nullable: true),
                    USEREMAIL = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BILLINGDAY = table.Column<int>(type: "int", nullable: true),
                    BILLINGSTATUS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DELIVERYSTATUS = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ROUTERMODEL = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BARANGAY = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    CITY = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    REGION = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    LCPNAPPORT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    USAGETYPE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RENTER = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ATTACHMENT1 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ATTACHMENT2 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ATTACHMENT3 = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    REFERREDBY = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    SECONDCONTACTNUMBER = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ADDRESSCOORDINATES = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    REFERRERSACCOUNTNUMBER = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false),
                    Created = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LastModified = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BILLING_DETAILS", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BILLING_DETAILS");
        }
    }
}
