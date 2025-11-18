using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _1286265_AddMoreEntityAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MaritalStatus",
                columns: table => new
                {
                    MaritalStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaritalStatusName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaritalStatus", x => x.MaritalStatusId);
                });

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 14, 4, 3, 22, 285, DateTimeKind.Local).AddTicks(9806));

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 4, 3, 22, 285, DateTimeKind.Local).AddTicks(9809));

            migrationBuilder.InsertData(
                table: "MaritalStatus",
                columns: new[] { "MaritalStatusId", "MaritalStatusName" },
                values: new object[,]
                {
                    { 1, "Single" },
                    { 2, "Married" }
                });

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 4, 3, 22, 285, DateTimeKind.Local).AddTicks(9746));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 25, 4, 3, 22, 285, DateTimeKind.Local).AddTicks(9753));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 27, 4, 3, 22, 285, DateTimeKind.Local).AddTicks(9759));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 3, 22, 285, DateTimeKind.Local).AddTicks(9630));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 3, 22, 285, DateTimeKind.Local).AddTicks(9634));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 3, 22, 285, DateTimeKind.Local).AddTicks(9637));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaritalStatus");

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 14, 3, 54, 52, 984, DateTimeKind.Local).AddTicks(9951));

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 3, 54, 52, 984, DateTimeKind.Local).AddTicks(9954));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 3, 54, 52, 984, DateTimeKind.Local).AddTicks(9874));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 25, 3, 54, 52, 984, DateTimeKind.Local).AddTicks(9885));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 27, 3, 54, 52, 984, DateTimeKind.Local).AddTicks(9888));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 3, 54, 52, 984, DateTimeKind.Local).AddTicks(9703));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 3, 54, 52, 984, DateTimeKind.Local).AddTicks(9706));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 3, 54, 52, 984, DateTimeKind.Local).AddTicks(9709));
        }
    }
}
