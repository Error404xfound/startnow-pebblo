using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace startnow_pebblo.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TemplateSubtask",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Microcopy", "OrderNo", "TemplateTaskId", "Title", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Just open them. That is the whole step.", 1, 1, "Open your notes", "System" },
                    { 2, "System", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "One page only.", 2, 1, "Read one page", "System" },
                    { 3, "System", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A rough idea is fine.", 1, 2, "Pick a date and venue", "System" }
                });

            migrationBuilder.InsertData(
                table: "TemplateTask",
                columns: new[] { "Id", "Category", "CoinValue", "CreatedBy", "DateCreated", "DateUpdated", "Details", "EstimatedTime", "Title", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "Study", 10, "System", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Placeholder template for testing.", 60, "Placeholder: revise one chapter", "System" },
                    { 2, "CCA", 10, "System", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Placeholder template for testing.", 90, "Placeholder: plan a CCA event", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TemplateSubtask",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TemplateSubtask",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TemplateSubtask",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TemplateTask",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TemplateTask",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
