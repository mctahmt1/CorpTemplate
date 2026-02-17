using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CorpTemplate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserDefaultRoleSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("f15d04e6-5600-4f34-ae90-b935470f99fc"), "User" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("f15d04e6-5600-4f34-ae90-b935470f99fc"));
        }
    }
}
