using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _1286265_blank_StoredProcedureforBlog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 14, 4, 9, 33, 450, DateTimeKind.Local).AddTicks(8293));

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 4, 9, 33, 450, DateTimeKind.Local).AddTicks(8296));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 4, 9, 33, 450, DateTimeKind.Local).AddTicks(8233));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 25, 4, 9, 33, 450, DateTimeKind.Local).AddTicks(8245));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 27, 4, 9, 33, 450, DateTimeKind.Local).AddTicks(8247));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 9, 33, 450, DateTimeKind.Local).AddTicks(8116));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 9, 33, 450, DateTimeKind.Local).AddTicks(8120));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 9, 33, 450, DateTimeKind.Local).AddTicks(8122));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
