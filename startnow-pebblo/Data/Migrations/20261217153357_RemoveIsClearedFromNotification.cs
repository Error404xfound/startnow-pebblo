using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace startnow_pebblo.Migrations
{
    /// <inheritdoc />
    public partial class RemoveIsClearedFromNotification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsClear",
                table: "UserNotification");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsClear",
                table: "UserNotification",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
