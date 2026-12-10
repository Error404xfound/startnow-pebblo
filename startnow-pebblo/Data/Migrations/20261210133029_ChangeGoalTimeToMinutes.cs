using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace startnow_pebblo.Migrations
{
    /// <inheritdoc />
    public partial class ChangeGoalTimeToMinutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "GoalTime",
                table: "FocusSession",
                type: "int",
                nullable: false,
                oldClrType: typeof(TimeSpan),
                oldType: "time");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<TimeSpan>(
                name: "GoalTime",
                table: "FocusSession",
                type: "time",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
