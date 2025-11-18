using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSpForReview : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
         migrationBuilder.Sql(@"
            CREATE PROCEDURE spAddReview
                @UserID INT,
                @CourseID INT,
                @Rating INT,
                @ReviewText NVARCHAR(350) = NULL
            AS
            BEGIN
                INSERT INTO Reviews (UserID, CourseID, Rating, ReviewText, CreatedAt)
                VALUES (@UserID, @CourseID, @Rating, @ReviewText, GETDATE());
                SELECT SCOPE_IDENTITY() AS NewReviewID;
            END
            ");

         migrationBuilder.Sql(@"
            CREATE PROCEDURE spUpdateReview
                @ReviewID INT,
                @Rating INT = NULL,
                @ReviewText NVARCHAR(350) = NULL
            AS
            BEGIN
                UPDATE Reviews
                SET
                    Rating = ISNULL(@Rating, Rating),
                    ReviewText = ISNULL(@ReviewText, ReviewText)
                WHERE ReviewID = @ReviewID;
            END
            ");

         migrationBuilder.Sql(@"
            CREATE PROCEDURE spDeleteReview
                  @ReviewID INT
            AS
            BEGIN
                  DELETE FROM Reviews WHERE ReviewID = @ReviewID;
            END
            ");

         migrationBuilder.Sql(@"
            CREATE PROCEDURE spGetReviewByID
                @ReviewID INT
            AS
            BEGIN
                SELECT * FROM Reviews WHERE ReviewID = @ReviewID;
            END
            ");

         migrationBuilder.Sql(@"
            CREATE PROCEDURE spGetReviewsByCourse
                @CourseID INT
            AS
            BEGIN
                SELECT * FROM Reviews WHERE CourseID = @CourseID ORDER BY CreatedAt DESC;
            END
            ");
         migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 18, 12, 4, 613, DateTimeKind.Local).AddTicks(1739));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 18, 12, 4, 613, DateTimeKind.Local).AddTicks(1743));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 18, 12, 4, 613, DateTimeKind.Local).AddTicks(1746));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
