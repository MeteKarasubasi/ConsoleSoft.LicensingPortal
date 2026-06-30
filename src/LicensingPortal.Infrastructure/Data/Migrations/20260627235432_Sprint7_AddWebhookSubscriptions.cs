using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LicensingPortal.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Sprint7_AddWebhookSubscriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WebhookSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Events = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Secret = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebhookSubscriptions", x => x.Id);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WebhookSubscriptions");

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
        }
    }
}
