using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LicensingPortal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerQueryFilter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Customers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Customers",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Notes",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 744, DateTimeKind.Utc).AddTicks(450));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 744, DateTimeKind.Utc).AddTicks(1060));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 744, DateTimeKind.Utc).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 744, DateTimeKind.Utc).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 744, DateTimeKind.Utc).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 744, DateTimeKind.Utc).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 744, DateTimeKind.Utc).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 744, DateTimeKind.Utc).AddTicks(1070));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 743, DateTimeKind.Utc).AddTicks(2210));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 743, DateTimeKind.Utc).AddTicks(3150));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 743, DateTimeKind.Utc).AddTicks(3160));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 743, DateTimeKind.Utc).AddTicks(3160));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 743, DateTimeKind.Utc).AddTicks(3160));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 23, 13, 15, 741, DateTimeKind.Utc).AddTicks(1510));
        }
    }
}
