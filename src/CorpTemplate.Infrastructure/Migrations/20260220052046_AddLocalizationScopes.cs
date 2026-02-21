using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CorpTemplate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalizationScopes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Scope",
                table: "LocalizationSettings",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "LocalizationSettings",
                keyColumn: "Id",
                keyValue: new Guid("f57ca763-2be4-4a31-a11c-211eafbc48aa"),
                column: "Scope",
                value: "Web");

            migrationBuilder.InsertData(
                table: "LocalizationSettings",
                columns: new[] { "Id", "DefaultCulture", "EnabledCultures", "Scope", "UseLanguagePrefixWhenMultiple" },
                values: new object[] { new Guid("bf5f4078-df6b-4f5f-9d2d-09f9e3a81e5f"), "tr-TR", "[\"tr-TR\",\"en-US\"]", "Admin", false });

            migrationBuilder.CreateIndex(
                name: "IX_LocalizationSettings_Scope",
                table: "LocalizationSettings",
                column: "Scope",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_LocalizationSettings_Scope",
                table: "LocalizationSettings");

            migrationBuilder.DeleteData(
                table: "LocalizationSettings",
                keyColumn: "Id",
                keyValue: new Guid("bf5f4078-df6b-4f5f-9d2d-09f9e3a81e5f"));

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "LocalizationSettings");
        }
    }
}
