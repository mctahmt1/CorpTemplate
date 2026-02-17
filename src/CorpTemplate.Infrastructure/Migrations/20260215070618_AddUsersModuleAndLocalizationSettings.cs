using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CorpTemplate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersModuleAndLocalizationSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.CreateTable(
                name: "LocalizationSettings",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DefaultCulture = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    EnabledCultures = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UseLanguagePrefixWhenMultiple = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalizationSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ManagedUsers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManagedUsers", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "LocalizationSettings",
                columns: new[] { "Id", "DefaultCulture", "EnabledCultures", "UseLanguagePrefixWhenMultiple" },
                values: new object[] { new Guid("f57ca763-2be4-4a31-a11c-211eafbc48aa"), "tr-TR", "[\"tr-TR\"]", true });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0f253f6f-03ec-4b8c-bd3f-cbc1d39f4802"),
                columns: new[] { "Code", "Name" },
                values: new object[] { "users.update", "Users Update" });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("1a721f1f-2477-40e6-a0f5-5502ea89d2e8"),
                columns: new[] { "Code", "Name" },
                values: new object[] { "users.read", "Users Read" });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("80355055-726a-49d5-9ad8-3bf6455db28e"),
                columns: new[] { "Code", "Name" },
                values: new object[] { "users.delete", "Users Delete" });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d51329a4-c80f-4ed3-a5f9-5923b90d4918"),
                columns: new[] { "Code", "Name" },
                values: new object[] { "users.create", "Users Create" });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[] { new Guid("2dcf885a-7d4b-433a-a45f-2436da6c2f8f"), "settings.update", "Settings Update" });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "PermissionId", "RoleId" },
                values: new object[] { new Guid("2dcf885a-7d4b-433a-a45f-2436da6c2f8f"), new Guid("4f9f3974-8f4f-4e0a-a785-cf9d4548f730") });

            migrationBuilder.CreateIndex(
                name: "IX_ManagedUsers_Email",
                table: "ManagedUsers",
                column: "Email",
                unique: true,
                filter: "[IsDeleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocalizationSettings");

            migrationBuilder.DropTable(
                name: "ManagedUsers");

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumns: new[] { "PermissionId", "RoleId" },
                keyValues: new object[] { new Guid("2dcf885a-7d4b-433a-a45f-2436da6c2f8f"), new Guid("4f9f3974-8f4f-4e0a-a785-cf9d4548f730") });

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("2dcf885a-7d4b-433a-a45f-2436da6c2f8f"));

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("0f253f6f-03ec-4b8c-bd3f-cbc1d39f4802"),
                columns: new[] { "Code", "Name" },
                values: new object[] { "customers.update", "Customers Update" });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("1a721f1f-2477-40e6-a0f5-5502ea89d2e8"),
                columns: new[] { "Code", "Name" },
                values: new object[] { "customers.read", "Customers Read" });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("80355055-726a-49d5-9ad8-3bf6455db28e"),
                columns: new[] { "Code", "Name" },
                values: new object[] { "customers.delete", "Customers Delete" });

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("d51329a4-c80f-4ed3-a5f9-5923b90d4918"),
                columns: new[] { "Code", "Name" },
                values: new object[] { "customers.create", "Customers Create" });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_Email",
                table: "Customers",
                column: "Email",
                unique: true,
                filter: "[IsDeleted] = 0");
        }
    }
}
