using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace startnow_pebblo.Migrations
{
    /// <inheritdoc />
    public partial class ChangeGoalTimeToMinutes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoalTime",
                table: "FocusSession");

            migrationBuilder.AddColumn<int>(
                name: "GoalTime",
                table: "FocusSession",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GoalTime",
                table: "FocusSession");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "GoalTime",
                table: "FocusSession",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));
        }
    }
}
