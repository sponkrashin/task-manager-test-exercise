using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskManager.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTasksRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentId",
                table: "task_item",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "task_relationship",
                columns: table => new
                {
                    task_id = table.Column<Guid>(type: "uuid", nullable: false),
                    related_to_id = table.Column<Guid>(type: "uuid", nullable: false),
                    relationship = table.Column<string>(type: "varchar(100)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_task_relationship", x => new { x.task_id, x.related_to_id });
                    table.ForeignKey(
                        name: "FK_task_relationship_task_item_related_to_id",
                        column: x => x.related_to_id,
                        principalTable: "task_item",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_task_relationship_task_item_task_id",
                        column: x => x.task_id,
                        principalTable: "task_item",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_task_item_ParentId",
                table: "task_item",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_task_relationship_related_to_id",
                table: "task_relationship",
                column: "related_to_id");

            migrationBuilder.AddForeignKey(
                name: "FK_task_item_task_item_ParentId",
                table: "task_item",
                column: "ParentId",
                principalTable: "task_item",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_task_item_task_item_ParentId",
                table: "task_item");

            migrationBuilder.DropTable(
                name: "task_relationship");

            migrationBuilder.DropIndex(
                name: "IX_task_item_ParentId",
                table: "task_item");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "task_item");
        }
    }
}
