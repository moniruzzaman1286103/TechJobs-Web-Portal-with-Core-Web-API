using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechJobs.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _1286265_AddUserAndRoleToDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    RefeshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiryTme = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "RoleName" },
                values: new object[,]
                {
                    { 1, "JobSeeker" },
                    { 2, "Employer" },
                    { 3, "Admin" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "CreatedAt", "Email", "FirstName", "LastName", "PasswordHash", "Phone", "RefeshToken", "RefreshTokenExpiryTme", "RoleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 27, 22, 14, 35, 68, DateTimeKind.Local).AddTicks(3772), "hamid@gmail.com", "Hamidur", "Rahamn", "aXImU1SnXoL9sDvlAKLJccIrx5YzO59nAKK0RQnx1uN+uEN0dRmAf0Ipg1aQ/4OH5xZSUvn4rhIJ4HkOEOZNHw==", "01634567890", "", null, 1 },
                    { 2, new DateTime(2025, 6, 27, 22, 14, 35, 68, DateTimeKind.Local).AddTicks(3775), "Hasan@yahoo.com", "Jahid", "Hasan", "Isll4zB1PN3UTTfDrHcYek+gCE2e5whxNZaG7uB6gwJCHXrFu5F/2lw93zspDaogGRO4vWqoi/Y5eAmBGJZIXg==", "01987654321", "", null, 2 },
                    { 3, new DateTime(2025, 6, 27, 22, 14, 35, 68, DateTimeKind.Local).AddTicks(3777), "hakim@gmail.com", "Hakimuzzaman", "Khan", "LG+88FKj8nkFYOtg8cc9o0TcQknX2zZ0ahOmqtNEC+j+0O+gt1lgZbL3kZloE/N+Y2d3Ve54o3RAY5RvIayP9w==", "01789654135", "", null, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
