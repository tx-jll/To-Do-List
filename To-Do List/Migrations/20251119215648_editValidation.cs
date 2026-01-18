using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace To_Do_List.Migrations
{
    /// <inheritdoc />
    public partial class editValidation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_toDoItems_AspNetUsers_UserId",
                table: "toDoItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_toDoItems",
                table: "toDoItems");

            migrationBuilder.RenameTable(
                name: "toDoItems",
                newName: "ToDoItems");

            migrationBuilder.RenameIndex(
                name: "IX_toDoItems_UserId",
                table: "ToDoItems",
                newName: "IX_ToDoItems_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ToDoItems",
                table: "ToDoItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ToDoItems_AspNetUsers_UserId",
                table: "ToDoItems",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ToDoItems_AspNetUsers_UserId",
                table: "ToDoItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ToDoItems",
                table: "ToDoItems");

            migrationBuilder.RenameTable(
                name: "ToDoItems",
                newName: "toDoItems");

            migrationBuilder.RenameIndex(
                name: "IX_ToDoItems_UserId",
                table: "toDoItems",
                newName: "IX_toDoItems_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_toDoItems",
                table: "toDoItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_toDoItems_AspNetUsers_UserId",
                table: "toDoItems",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
