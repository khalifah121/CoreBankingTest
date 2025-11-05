using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreBankingTest.DAL.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "AccountId",
                keyValue: new Guid("c3d4e5f6-3456-7890-cde1-345678901cde"),
                column: "DateOpened",
                value: new DateTime(2025, 10, 16, 5, 7, 19, 23, DateTimeKind.Utc).AddTicks(6591));

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: new Guid("a1b2c3d4-1234-5678-9abc-123456789abc"),
                columns: new[] { "DateCreated", "DateOfBirth" },
                values: new object[] { new DateTime(2025, 10, 6, 5, 7, 19, 23, DateTimeKind.Utc).AddTicks(5909), new DateTime(2025, 10, 6, 5, 7, 19, 23, DateTimeKind.Utc).AddTicks(5922) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "AccountId",
                keyValue: new Guid("c3d4e5f6-3456-7890-cde1-345678901cde"),
                column: "DateOpened",
                value: new DateTime(2025, 10, 16, 6, 19, 5, 254, DateTimeKind.Utc).AddTicks(3254));

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: new Guid("a1b2c3d4-1234-5678-9abc-123456789abc"),
                columns: new[] { "DateCreated", "DateOfBirth" },
                values: new object[] { new DateTime(2025, 10, 6, 6, 19, 5, 254, DateTimeKind.Utc).AddTicks(2943), new DateTime(2025, 10, 6, 6, 19, 5, 254, DateTimeKind.Utc).AddTicks(2952) });
        }
    }
}
