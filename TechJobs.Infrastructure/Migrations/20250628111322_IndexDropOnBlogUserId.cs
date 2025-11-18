using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IndexDropOnBlogUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Blogs_UserID",
                table: "Blogs");

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 17, 13, 21, 766, DateTimeKind.Local).AddTicks(9770));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 17, 13, 21, 766, DateTimeKind.Local).AddTicks(9773));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 17, 13, 21, 766, DateTimeKind.Local).AddTicks(9776));

            migrationBuilder.CreateIndex(
                name: "IX_Blogs_UserID",
                table: "Blogs",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Blogs_UserID",
                table: "Blogs");

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 14, 4, 11, 4, 603, DateTimeKind.Local).AddTicks(5104));

            migrationBuilder.UpdateData(
                table: "Blogs",
                keyColumn: "BlogID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 4, 11, 4, 603, DateTimeKind.Local).AddTicks(5106));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 4, 11, 4, 603, DateTimeKind.Local).AddTicks(5044));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 25, 4, 11, 4, 603, DateTimeKind.Local).AddTicks(5051));

            migrationBuilder.UpdateData(
                table: "Reviews",
                keyColumn: "ReviewID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 27, 4, 11, 4, 603, DateTimeKind.Local).AddTicks(5053));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 11, 4, 603, DateTimeKind.Local).AddTicks(4857));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 11, 4, 603, DateTimeKind.Local).AddTicks(4861));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 4, 11, 4, 603, DateTimeKind.Local).AddTicks(4864));

            migrationBuilder.CreateIndex(
                name: "IX_Blogs_UserID",
                table: "Blogs",
                column: "UserID",
                unique: true,
                filter: "[UserID] IS NOT NULL");
        }
    }
}
