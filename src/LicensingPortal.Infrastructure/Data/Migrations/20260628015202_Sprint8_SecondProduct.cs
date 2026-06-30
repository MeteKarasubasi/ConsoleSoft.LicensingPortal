using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LicensingPortal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Sprint8_SecondProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Code", "CreatedAt", "Description", "IsActive", "Name", "PublicKeyPem" },
                values: new object[] { 2, "XSOFT", new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc), "ConsoleSoft.X demo ürünü", true, "ConsoleSoft.X", "-----BEGIN PUBLIC KEY-----\nMIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA0xO0tc4yG5N1p5Z1p5Z1\np5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1\np5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1\np5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1\np5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1p5Z1\npQIDAQAB\n-----END PUBLIC KEY-----" });

            migrationBuilder.InsertData(
                table: "Features",
                columns: new[] { "Id", "Code", "CreatedAt", "Description", "IsActive", "Name", "ProductId" },
                values: new object[,]
                {
                    { 9, "Core", new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc), "", true, "Çekirdek", 2 },
                    { 10, "Reporting", new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc), "", true, "Raporlama", 2 }
                });

            migrationBuilder.InsertData(
                table: "LicensePolicies",
                columns: new[] { "Id", "AllowedFeaturesJson", "CreatedAt", "DefaultMaxMachines", "DefaultMaxUsers", "DefaultValidityDays", "Description", "IsActive", "Name", "ProductId", "Type" },
                values: new object[] { 6, "[]", new DateTime(2026, 6, 28, 0, 0, 0, 0, DateTimeKind.Utc), null, null, 365, "", true, "XSOFT-Annual", 2, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(8270));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(8900));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(8900));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(8900));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(8900));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(8900));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(8910));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(8910));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(190));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(1150));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(1150));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(1150));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 526, DateTimeKind.Utc).AddTicks(1150));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 54, 31, 523, DateTimeKind.Utc).AddTicks(9500));
        }
    }
}
