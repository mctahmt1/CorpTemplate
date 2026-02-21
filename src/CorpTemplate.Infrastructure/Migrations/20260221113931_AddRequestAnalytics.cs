using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CorpTemplate.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRequestAnalytics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DailyRequestMetrics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateUtc = table.Column<DateTime>(type: "date", nullable: false),
                    Channel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TotalRequests = table.Column<int>(type: "int", nullable: false),
                    FailedRequests = table.Column<int>(type: "int", nullable: false),
                    UniqueVisitors = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyRequestMetrics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DailyRequestVisitors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateUtc = table.Column<DateTime>(type: "date", nullable: false),
                    Channel = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    VisitorHash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    FirstSeenAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DailyRequestVisitors", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DailyRequestMetrics_DateUtc_Channel",
                table: "DailyRequestMetrics",
                columns: new[] { "DateUtc", "Channel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DailyRequestVisitors_DateUtc_Channel_VisitorHash",
                table: "DailyRequestVisitors",
                columns: new[] { "DateUtc", "Channel", "VisitorHash" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DailyRequestMetrics");

            migrationBuilder.DropTable(
                name: "DailyRequestVisitors");
        }
    }
}
