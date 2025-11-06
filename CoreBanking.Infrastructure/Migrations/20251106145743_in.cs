using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreBankingTest.DAL.Migrations
{
    /// <inheritdoc />
    public partial class @in : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BVN",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "CreditScore",
                table: "Customers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Accounts",
                keyColumn: "AccountId",
                keyValue: new Guid("c3d4e5f6-3456-7890-cde1-345678901cde"),
                column: "DateOpened",
                value: new DateTime(2025, 10, 17, 14, 57, 42, 247, DateTimeKind.Utc).AddTicks(6153));

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: new Guid("a1b2c3d4-1234-5678-9abc-123456789abc"),
                columns: new[] { "Address", "BVN", "CreditScore", "DateCreated", "DateOfBirth", "PhoneNumber" },
                values: new object[] { "Og0-Oluwa", "20000000000", 40, new DateTime(2025, 10, 7, 14, 57, 42, 247, DateTimeKind.Utc).AddTicks(5371), new DateTime(1995, 11, 6, 14, 57, 42, 247, DateTimeKind.Utc).AddTicks(5323), "555-0101" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BVN",
                table: "Customers");

            migrationBuilder.DropColumn(
                name: "CreditScore",
                table: "Customers");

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
                columns: new[] { "Address", "DateCreated", "DateOfBirth", "PhoneNumber" },
                values: new object[] { "13,Oshinowo street abule osho", new DateTime(2025, 10, 6, 5, 7, 19, 23, DateTimeKind.Utc).AddTicks(5909), new DateTime(2025, 10, 6, 5, 7, 19, 23, DateTimeKind.Utc).AddTicks(5922), "08134570701" });
        }
    }
}
