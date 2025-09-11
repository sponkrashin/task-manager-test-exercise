using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCascadeDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_item_task_item_ParentId",
                table: "task_item");

            migrationBuilder.AddForeignKey(
                name: "FK_task_item_task_item_ParentId",
                table: "task_item",
                column: "ParentId",
                principalTable: "task_item",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_item_task_item_ParentId",
                table: "task_item");

            migrationBuilder.AddForeignKey(
                name: "FK_task_item_task_item_ParentId",
                table: "task_item",
                column: "ParentId",
                principalTable: "task_item",
                principalColumn: "Id");
        }
    }
}
