using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LicensingPortal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installations_Customers_CustomerId",
                table: "Installations");

            migrationBuilder.DropForeignKey(
                name: "FK_Installations_Products_ProductId",
                table: "Installations");

            migrationBuilder.DropForeignKey(
                name: "FK_Licenses_Installations_InstallationId",
                table: "Licenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Licenses_LicensePolicies_LicensePolicyId",
                table: "Licenses");

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "Customers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Customers",
                type: "bit",
                nullable: false,
                defaultValue: false);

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

            migrationBuilder.AddForeignKey(
                name: "FK_Installations_Customers_CustomerId",
                table: "Installations",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Installations_Products_ProductId",
                table: "Installations",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Licenses_Installations_InstallationId",
                table: "Licenses",
                column: "InstallationId",
                principalTable: "Installations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Licenses_LicensePolicies_LicensePolicyId",
                table: "Licenses",
                column: "LicensePolicyId",
                principalTable: "LicensePolicies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Installations_Customers_CustomerId",
                table: "Installations");

            migrationBuilder.DropForeignKey(
                name: "FK_Installations_Products_ProductId",
                table: "Installations");

            migrationBuilder.DropForeignKey(
                name: "FK_Licenses_Installations_InstallationId",
                table: "Licenses");

            migrationBuilder.DropForeignKey(
                name: "FK_Licenses_LicensePolicies_LicensePolicyId",
                table: "Licenses");

            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Customers");

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 883, DateTimeKind.Utc).AddTicks(460));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 883, DateTimeKind.Utc).AddTicks(1080));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 883, DateTimeKind.Utc).AddTicks(1080));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 883, DateTimeKind.Utc).AddTicks(1080));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 883, DateTimeKind.Utc).AddTicks(1080));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 883, DateTimeKind.Utc).AddTicks(1080));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 883, DateTimeKind.Utc).AddTicks(1080));

            migrationBuilder.UpdateData(
                table: "Features",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 883, DateTimeKind.Utc).AddTicks(1080));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 882, DateTimeKind.Utc).AddTicks(2340));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 882, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 882, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 882, DateTimeKind.Utc).AddTicks(3300));

            migrationBuilder.UpdateData(
                table: "LicensePolicies",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 882, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 6, 27, 22, 26, 52, 880, DateTimeKind.Utc).AddTicks(1290));

            migrationBuilder.AddForeignKey(
                name: "FK_Installations_Customers_CustomerId",
                table: "Installations",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Installations_Products_ProductId",
                table: "Installations",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Licenses_Installations_InstallationId",
                table: "Licenses",
                column: "InstallationId",
                principalTable: "Installations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Licenses_LicensePolicies_LicensePolicyId",
                table: "Licenses",
                column: "LicensePolicyId",
                principalTable: "LicensePolicies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
