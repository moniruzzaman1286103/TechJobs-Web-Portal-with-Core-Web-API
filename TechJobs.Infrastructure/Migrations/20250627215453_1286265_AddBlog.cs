using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _1286265_AddBlog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Blog_Users_UserID",
                table: "Blog");

            migrationBuilder.DropForeignKey(
                name: "FK_BlogVideo_Blog_BlogID",
                table: "BlogVideo");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Course_CourseID",
                table: "Review");

            migrationBuilder.DropForeignKey(
                name: "FK_Review_Users_UserID",
                table: "Review");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Review",
                table: "Review");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Course",
                table: "Course");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BlogVideo",
                table: "BlogVideo");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Blog",
                table: "Blog");

            migrationBuilder.RenameTable(
                name: "Review",
                newName: "Reviews");

            migrationBuilder.RenameTable(
                name: "Course",
                newName: "Courses");

            migrationBuilder.RenameTable(
                name: "BlogVideo",
                newName: "BlogVideos");

            migrationBuilder.RenameTable(
                name: "Blog",
                newName: "Blogs");

            migrationBuilder.RenameIndex(
                name: "IX_Review_UserID",
                table: "Reviews",
                newName: "IX_Reviews_UserID");

            migrationBuilder.RenameIndex(
                name: "IX_Review_CourseID",
                table: "Reviews",
                newName: "IX_Reviews_CourseID");

            migrationBuilder.RenameIndex(
                name: "IX_BlogVideo_BlogID",
                table: "BlogVideos",
                newName: "IX_BlogVideos_BlogID");

            migrationBuilder.RenameIndex(
                name: "IX_Blog_UserID",
                table: "Blogs",
                newName: "IX_Blogs_UserID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Reviews",
                table: "Reviews",
                column: "ReviewID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Courses",
                table: "Courses",
                column: "CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BlogVideos",
                table: "BlogVideos",
                column: "BlogVideoID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Blogs",
                table: "Blogs",
                column: "BlogID");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Blogs_Users_UserID",
                table: "Blogs",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BlogVideos_Blogs_BlogID",
                table: "BlogVideos",
                column: "BlogID",
                principalTable: "Blogs",
                principalColumn: "BlogID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Courses_CourseID",
                table: "Reviews",
                column: "CourseID",
                principalTable: "Courses",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_Users_UserID",
                table: "Reviews",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Blogs_Users_UserID",
                table: "Blogs");

            migrationBuilder.DropForeignKey(
                name: "FK_BlogVideos_Blogs_BlogID",
                table: "BlogVideos");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Courses_CourseID",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_Users_UserID",
                table: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Reviews",
                table: "Reviews");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Courses",
                table: "Courses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BlogVideos",
                table: "BlogVideos");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Blogs",
                table: "Blogs");

            migrationBuilder.RenameTable(
                name: "Reviews",
                newName: "Review");

            migrationBuilder.RenameTable(
                name: "Courses",
                newName: "Course");

            migrationBuilder.RenameTable(
                name: "BlogVideos",
                newName: "BlogVideo");

            migrationBuilder.RenameTable(
                name: "Blogs",
                newName: "Blog");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_UserID",
                table: "Review",
                newName: "IX_Review_UserID");

            migrationBuilder.RenameIndex(
                name: "IX_Reviews_CourseID",
                table: "Review",
                newName: "IX_Review_CourseID");

            migrationBuilder.RenameIndex(
                name: "IX_BlogVideos_BlogID",
                table: "BlogVideo",
                newName: "IX_BlogVideo_BlogID");

            migrationBuilder.RenameIndex(
                name: "IX_Blogs_UserID",
                table: "Blog",
                newName: "IX_Blog_UserID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Review",
                table: "Review",
                column: "ReviewID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Course",
                table: "Course",
                column: "CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BlogVideo",
                table: "BlogVideo",
                column: "BlogVideoID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Blog",
                table: "Blog",
                column: "BlogID");

            migrationBuilder.UpdateData(
                table: "Blog",
                keyColumn: "BlogID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 14, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9634));

            migrationBuilder.UpdateData(
                table: "Blog",
                keyColumn: "BlogID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9636));

            migrationBuilder.UpdateData(
                table: "Review",
                keyColumn: "ReviewID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 21, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9579));

            migrationBuilder.UpdateData(
                table: "Review",
                keyColumn: "ReviewID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 25, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9586));

            migrationBuilder.UpdateData(
                table: "Review",
                keyColumn: "ReviewID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 27, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9588));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9459));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9462));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 28, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9466));

            migrationBuilder.AddForeignKey(
                name: "FK_Blog_Users_UserID",
                table: "Blog",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BlogVideo_Blog_BlogID",
                table: "BlogVideo",
                column: "BlogID",
                principalTable: "Blog",
                principalColumn: "BlogID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Course_CourseID",
                table: "Review",
                column: "CourseID",
                principalTable: "Course",
                principalColumn: "CourseId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Review_Users_UserID",
                table: "Review",
                column: "UserID",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
