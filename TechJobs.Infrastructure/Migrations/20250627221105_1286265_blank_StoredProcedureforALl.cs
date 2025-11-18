using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _1286265_blank_StoredProcedureforALl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

         // Blog Procedures
            migrationBuilder.Sql(@"
               CREATE PROCEDURE spAddBlog
                   @Title NVARCHAR(255),
                   @Content NVARCHAR(MAX),
                   @UserID INT = NULL
               AS
               BEGIN
                   INSERT INTO Blogs (Title, Content, UserID, CreatedAt)
                   VALUES (@Title, @Content, @UserID, GETDATE());
               END
               ");

            migrationBuilder.Sql(@"
               CREATE PROCEDURE spGetAllBlog
               AS
               BEGIN
                     SELECT * FROM Blogs;
               END
               ");

            migrationBuilder.Sql(@"
               CREATE PROCEDURE spGetBlogById
                   @BlogID INT
               AS
               BEGIN
                   SELECT * FROM Blogs WHERE BlogID = @BlogID;
               END
               ");

            migrationBuilder.Sql(@"
               CREATE PROCEDURE spUpdateBlog
                   @BlogID INT,
                   @Title NVARCHAR(255),
                   @Content NVARCHAR(MAX),
                   @UserID INT = NULL
               AS
               BEGIN
                   UPDATE Blogs
                   SET Title = @Title,
                       Content = @Content,
                       UserID = @UserID
                   WHERE BlogID = @BlogID;
               END
               ");

            migrationBuilder.Sql(@"
               CREATE PROCEDURE spDeleteBlog
                     @BlogID INT
               AS
               BEGIN
                     DELETE FROM Blogs WHERE BlogID = @BlogID;
               END
               ");

            // BlogVideo Procedures
            migrationBuilder.Sql(@"
               CREATE PROCEDURE spAddBlogVideo
                   @BlogID INT,
                   @VideoUrl NVARCHAR(500),
                   @Caption NVARCHAR(255) = NULL
               AS
               BEGIN
                   INSERT INTO BlogVideos (BlogID, VideoUrl, Caption)
                   VALUES (@BlogID, @VideoUrl, @Caption);
               END
               ");

            migrationBuilder.Sql(@"
               CREATE PROCEDURE spGetAllBlogVideo
               AS
               BEGIN
                   SELECT * FROM BlogVideos;
               END
               ");

            migrationBuilder.Sql(@"
               CREATE PROCEDURE spGetBlogVideoById
                     @BlogVideoID INT
               AS
               BEGIN
                     SELECT * FROM BlogVideos WHERE BlogVideoID = @BlogVideoID;
               END
               ");

            migrationBuilder.Sql(@"
               CREATE PROCEDURE spUpdateBlogVideo
                   @BlogVideoID INT,
                   @BlogID INT,
                   @VideoUrl NVARCHAR(500),
                   @Caption NVARCHAR(255) = NULL
               AS
               BEGIN
                   UPDATE BlogVideos
                   SET BlogID = @BlogID,
                       VideoUrl = @VideoUrl,
                       Caption = @Caption
                   WHERE BlogVideoID = @BlogVideoID;
               END
               ");

            migrationBuilder.Sql(@"
               CREATE PROCEDURE spDeleteBlogVideo
                   @BlogVideoID INT
               AS
               BEGIN
                   DELETE FROM BlogVideos WHERE BlogVideoID = @BlogVideoID;
               END
               ");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
    }
}
