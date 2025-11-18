using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddGetAllReviewsSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

         migrationBuilder.Sql(@"
            CREATE PROCEDURE spGetAllReview
            AS
            BEGIN
                SELECT * FROM Reviews
                ORDER BY CreatedAt DESC;
            END
            ");
         migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 18, 5, 25, 72, DateTimeKind.Local).AddTicks(8375));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 18, 5, 25, 72, DateTimeKind.Local).AddTicks(8379));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 18, 5, 25, 72, DateTimeKind.Local).AddTicks(8381));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 17, 57, 12, 926, DateTimeKind.Local).AddTicks(1391));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 17, 57, 12, 926, DateTimeKind.Local).AddTicks(1395));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 17, 57, 12, 926, DateTimeKind.Local).AddTicks(1399));
        }
    }
}
