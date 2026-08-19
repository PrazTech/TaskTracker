using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Migrations
{
    /// <inheritdoc />
    public partial class RenameTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks Tracker",
                table: "Tasks Tracker");

            migrationBuilder.RenameTable(
                name: "Tasks Tracker",
                newName: "Tasks_Tracker");

            migrationBuilder.RenameColumn(
                name: "Priority Level",
                table: "Tasks_Tracker",
                newName: "Priority_Level");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks_Tracker",
                table: "Tasks_Tracker",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks_Tracker",
                table: "Tasks_Tracker");

            migrationBuilder.RenameTable(
                name: "Tasks_Tracker",
                newName: "Tasks Tracker");

            migrationBuilder.RenameColumn(
                name: "Priority_Level",
                table: "Tasks Tracker",
                newName: "Priority Level");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks Tracker",
                table: "Tasks Tracker",
                column: "Id");
        }
    }
}
