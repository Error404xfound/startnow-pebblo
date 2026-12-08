using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace startnow_pebblo.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TemplateTaskId",
                table: "TaskItem");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "TaskList",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "FocusSession",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "CoinTransaction",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_UserNotification_TaskItemId",
                table: "UserNotification",
                column: "TaskItemId");

            migrationBuilder.CreateIndex(
                name: "IX_TemplateSubtask_TemplateTaskId",
                table: "TemplateSubtask",
                column: "TemplateTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskList_UserId",
                table: "TaskList",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskItem_TaskListId",
                table: "TaskItem",
                column: "TaskListId");

            migrationBuilder.CreateIndex(
                name: "IX_Subtask_TaskItemId",
                table: "Subtask",
                column: "TaskItemId");

            migrationBuilder.CreateIndex(
                name: "IX_FocusSession_UserId",
                table: "FocusSession",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CoinTransaction_UserId",
                table: "CoinTransaction",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CoinTransaction_AspNetUsers_UserId",
                table: "CoinTransaction",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FocusSession_AspNetUsers_UserId",
                table: "FocusSession",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Subtask_TaskItem_TaskItemId",
                table: "Subtask",
                column: "TaskItemId",
                principalTable: "TaskItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskItem_TaskList_TaskListId",
                table: "TaskItem",
                column: "TaskListId",
                principalTable: "TaskList",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskList_AspNetUsers_UserId",
                table: "TaskList",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TemplateSubtask_TemplateTask_TemplateTaskId",
                table: "TemplateSubtask",
                column: "TemplateTaskId",
                principalTable: "TemplateTask",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserNotification_TaskItem_TaskItemId",
                table: "UserNotification",
                column: "TaskItemId",
                principalTable: "TaskItem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CoinTransaction_AspNetUsers_UserId",
                table: "CoinTransaction");

            migrationBuilder.DropForeignKey(
                name: "FK_FocusSession_AspNetUsers_UserId",
                table: "FocusSession");

            migrationBuilder.DropForeignKey(
                name: "FK_Subtask_TaskItem_TaskItemId",
                table: "Subtask");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskItem_TaskList_TaskListId",
                table: "TaskItem");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskList_AspNetUsers_UserId",
                table: "TaskList");

            migrationBuilder.DropForeignKey(
                name: "FK_TemplateSubtask_TemplateTask_TemplateTaskId",
                table: "TemplateSubtask");

            migrationBuilder.DropForeignKey(
                name: "FK_UserNotification_TaskItem_TaskItemId",
                table: "UserNotification");

            migrationBuilder.DropIndex(
                name: "IX_UserNotification_TaskItemId",
                table: "UserNotification");

            migrationBuilder.DropIndex(
                name: "IX_TemplateSubtask_TemplateTaskId",
                table: "TemplateSubtask");

            migrationBuilder.DropIndex(
                name: "IX_TaskList_UserId",
                table: "TaskList");

            migrationBuilder.DropIndex(
                name: "IX_TaskItem_TaskListId",
                table: "TaskItem");

            migrationBuilder.DropIndex(
                name: "IX_Subtask_TaskItemId",
                table: "Subtask");

            migrationBuilder.DropIndex(
                name: "IX_FocusSession_UserId",
                table: "FocusSession");

            migrationBuilder.DropIndex(
                name: "IX_CoinTransaction_UserId",
                table: "CoinTransaction");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "TaskList",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "TemplateTaskId",
                table: "TaskItem",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "FocusSession",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "CoinTransaction",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
