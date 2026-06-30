using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LicensingPortal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditLogAndEmailTemplate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DetailsJson = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailTemplates", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "EmailTemplates",
                columns: new[] { "Id", "Body", "IsActive", "Name", "Subject" },
                values: new object[,]
                {
                    { 1, "Sayın {CustomerName},<br/><br/>Lisansınız <strong>{LicenseKey}</strong> için son kullanma tarihi <strong>{ExpiresAtUtc}</strong> olarak görünmektedir. Yenileme işlemi için lütfen bizimle iletişime geçin.<br/><br/>Saygılarımızla,<br/>ConsoleSoft", true, "LicenseExpiring30Days", "Lisansınızın Süresi Dolmak Üzere - {LicenseKey}" },
                    { 2, "Sayın {CustomerName},<br/><br/>Lisansınız <strong>{LicenseKey}</strong> için son kullanma tarihi <strong>{ExpiresAtUtc}</strong> itibarıyla sona ermiştir. Erişiminizi sürdürmek için lütfen lisansınızı yenileyin.<br/><br/>Saygılarımızla,<br/>ConsoleSoft", true, "LicenseExpired", "Lisansınızın Süresi Doldu - {LicenseKey}" }
                });

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 334, DateTimeKind.Utc).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 334, DateTimeKind.Utc).AddTicks(3520));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 334, DateTimeKind.Utc).AddTicks(3520));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 334, DateTimeKind.Utc).AddTicks(3520));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 334, DateTimeKind.Utc).AddTicks(3520));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 334, DateTimeKind.Utc).AddTicks(3520));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 334, DateTimeKind.Utc).AddTicks(3530));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 334, DateTimeKind.Utc).AddTicks(3530));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 333, DateTimeKind.Utc).AddTicks(1720));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 333, DateTimeKind.Utc).AddTicks(2790));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 333, DateTimeKind.Utc).AddTicks(2800));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 333, DateTimeKind.Utc).AddTicks(2800));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 333, DateTimeKind.Utc).AddTicks(2800));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 27, 2, 329, DateTimeKind.Utc).AddTicks(9530));

            migrationBuilder.CreateIndex(
                name: "IX_EmailTemplates_Name",
                table: "EmailTemplates",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "EmailTemplates");

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 645, DateTimeKind.Utc).AddTicks(620));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 645, DateTimeKind.Utc).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 645, DateTimeKind.Utc).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 645, DateTimeKind.Utc).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 645, DateTimeKind.Utc).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 645, DateTimeKind.Utc).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 645, DateTimeKind.Utc).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 645, DateTimeKind.Utc).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 644, DateTimeKind.Utc).AddTicks(2460));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 644, DateTimeKind.Utc).AddTicks(3400));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 644, DateTimeKind.Utc).AddTicks(3400));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 644, DateTimeKind.Utc).AddTicks(3400));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 644, DateTimeKind.Utc).AddTicks(3400));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 16, 41, 642, DateTimeKind.Utc).AddTicks(1440));
        }
    }
}
