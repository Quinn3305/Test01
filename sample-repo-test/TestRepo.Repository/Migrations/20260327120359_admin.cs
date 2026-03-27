using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TetPee.Repository.Migrations
{
    /// <inheritdoc />
    public partial class admin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "Password", "UpdatedAt", "is_deleted", "role" },
                values: new object[] { new Guid("9097ed00-c802-4d56-be36-65a43859517a"), new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "admin@gmail.com", "Admin", "PiedTeam", null, false, "Admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("9097ed00-c802-4d56-be36-65a43859517a"));
        }
    }
}
