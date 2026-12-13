using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace startnow_pebblo.Migrations
{
    /// <inheritdoc />
    public partial class LinkTemplatesToAdminAndTasks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminId",
                table: "TemplateTask",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TemplateTaskId",
                table: "TaskItem",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "TemplateTask",
                keyColumn: "Id",
                keyValue: 1,
                column: "AdminId",
                value: null);

            migrationBuilder.UpdateData(
                table: "TemplateTask",
                keyColumn: "Id",
                keyValue: 2,
                column: "AdminId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_TemplateTask_AdminId",
                table: "TemplateTask",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItem_TemplateTaskId",
                table: "TaskItem",
                column: "TemplateTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskItem_TemplateTask_TemplateTaskId",
                table: "TaskItem",
                column: "TemplateTaskId",
                principalTable: "TemplateTask",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TemplateTask_AspNetUsers_AdminId",
                table: "TemplateTask",
                column: "AdminId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TaskItem_TemplateTask_TemplateTaskId",
                table: "TaskItem");

            migrationBuilder.DropForeignKey(
                name: "FK_TemplateTask_AspNetUsers_AdminId",
                table: "TemplateTask");

            migrationBuilder.DropIndex(
                name: "IX_TemplateTask_AdminId",
                table: "TemplateTask");

            migrationBuilder.DropIndex(
                name: "IX_TaskItem_TemplateTaskId",
                table: "TaskItem");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "TemplateTask");

            migrationBuilder.DropColumn(
                name: "TemplateTaskId",
                table: "TaskItem");
        }
    }
}
