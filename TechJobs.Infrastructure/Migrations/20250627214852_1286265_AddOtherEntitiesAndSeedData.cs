using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _1286265_AddOtherEntitiesAndSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Blog",
                columns: table => new
                {
                    BlogID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blog", x => x.BlogID);
                    table.ForeignKey(
                        name: "FK_Blog_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Course",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseTitle = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CourseDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course", x => x.CourseId);
                });

            migrationBuilder.CreateTable(
                name: "Genders",
                columns: table => new
                {
                    GenderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GenderName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genders", x => x.GenderId);
                });

            migrationBuilder.CreateTable(
                name: "Nationalities",
                columns: table => new
                {
                    NationalityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NationalityName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nationalities", x => x.NationalityId);
                });

            migrationBuilder.CreateTable(
                name: "Religions",
                columns: table => new
                {
                    ReligionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReligionName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Religions", x => x.ReligionId);
                });

            migrationBuilder.CreateTable(
                name: "BlogVideo",
                columns: table => new
                {
                    BlogVideoID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BlogID = table.Column<int>(type: "int", nullable: false),
                    VideoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogVideo", x => x.BlogVideoID);
                    table.ForeignKey(
                        name: "FK_BlogVideo_Blog_BlogID",
                        column: x => x.BlogID,
                        principalTable: "Blog",
                        principalColumn: "BlogID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Review",
                columns: table => new
                {
                    ReviewID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    CourseID = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    ReviewText = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Review", x => x.ReviewID);
                    table.ForeignKey(
                        name: "FK_Review_Course_CourseID",
                        column: x => x.CourseID,
                        principalTable: "Course",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Review_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Blog",
                columns: new[] { "BlogID", "Content", "CreatedAt", "Title", "UserID" },
                values: new object[,]
                {
                    { 1, "Today we’re thrilled to announce our latest product... It ships with a host of new features.", new DateTime(2025, 6, 14, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9634), "Introducing Our New Product", 1 },
                    { 2, "In this post we explore ways to speed up your EF Core queries... covering AsNoTracking, batching, and compiled queries.", new DateTime(2025, 6, 21, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9636), "EF Core Performance Tips", 2 }
                });

            migrationBuilder.InsertData(
                table: "Course",
                columns: new[] { "CourseId", "CourseDescription", "CourseTitle" },
                values: new object[,]
                {
                    { 1, "Learn the basics of Entity Framework Core, from models to migrations.", "Getting Started with EF Core" },
                    { 2, "Deep dive into controllers, routing, model binding, and authentication.", "Building REST APIs in ASP.NET Core" }
                });

            migrationBuilder.InsertData(
                table: "Genders",
                columns: new[] { "GenderId", "GenderName" },
                values: new object[,]
                {
                    { 1, "Male" },
                    { 2, "Female" },
                    { 3, "Other" }
                });

            migrationBuilder.InsertData(
                table: "Nationalities",
                columns: new[] { "NationalityId", "NationalityName" },
                values: new object[,]
                {
                    { 1, "Bangladesh" },
                    { 2, "India" },
                    { 3, "Pakistan" },
                    { 4, "Nepal" },
                    { 5, "Sri Lanka" },
                    { 6, "Bhutan" },
                    { 7, "Maldives" },
                    { 8, "Afghanistan" }
                });

            migrationBuilder.InsertData(
                table: "Religions",
                columns: new[] { "ReligionId", "ReligionName" },
                values: new object[,]
                {
                    { 1, "Islam" },
                    { 2, "Hinduism" },
                    { 3, "Buddhism" },
                    { 4, "Christianity" },
                    { 5, "Other" }
                });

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

            migrationBuilder.InsertData(
                table: "BlogVideo",
                columns: new[] { "BlogVideoID", "BlogID", "Caption", "VideoUrl" },
                values: new object[,]
                {
                    { 1, 1, "Official Product Launch Demo", "https://youtu.be/efcore" },
                    { 2, 1, "Product Q&A Session", "https://youtu.be/asp-dotnetcore-mvc" },
                    { 3, 2, "EF Core Performance Deep Dive", "https://youtu.be/efcore-web-api" }
                });

            migrationBuilder.InsertData(
                table: "Review",
                columns: new[] { "ReviewID", "CourseID", "CreatedAt", "Rating", "ReviewText", "UserID" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 6, 21, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9579), 5, "Excellent course, learned a ton!", 1 },
                    { 2, 1, new DateTime(2025, 6, 25, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9586), 4, "Great content, but could use more examples.", 2 },
                    { 3, 2, new DateTime(2025, 6, 27, 3, 48, 51, 691, DateTimeKind.Local).AddTicks(9588), 3, "Good introduction, but a bit fast-paced.", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Blog_UserID",
                table: "Blog",
                column: "UserID",
                unique: true,
                filter: "[UserID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BlogVideo_BlogID",
                table: "BlogVideo",
                column: "BlogID");

            migrationBuilder.CreateIndex(
                name: "IX_Review_CourseID",
                table: "Review",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Review_UserID",
                table: "Review",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlogVideo");

            migrationBuilder.DropTable(
                name: "Genders");

            migrationBuilder.DropTable(
                name: "Nationalities");

            migrationBuilder.DropTable(
                name: "Religions");

            migrationBuilder.DropTable(
                name: "Review");

            migrationBuilder.DropTable(
                name: "Blog");

            migrationBuilder.DropTable(
                name: "Course");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 27, 22, 14, 35, 68, DateTimeKind.Local).AddTicks(3772));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 27, 22, 14, 35, 68, DateTimeKind.Local).AddTicks(3775));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 6, 27, 22, 14, 35, 68, DateTimeKind.Local).AddTicks(3777));
        }
    }
}
