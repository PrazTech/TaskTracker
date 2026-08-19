using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Migrations
{
    /// <inheritdoc />
    public partial class RenamePriorityLevelsColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks");

            migrationBuilder.RenameTable(
                name: "Tasks",
                newName: "Tasks Tracker");

            migrationBuilder.RenameColumn(
                name: "priority_levels",
                table: "Tasks Tracker",
                newName: "Priority Level");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks Tracker",
                table: "Tasks Tracker",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Tasks Tracker",
                table: "Tasks Tracker");

            migrationBuilder.RenameTable(
                name: "Tasks Tracker",
                newName: "Tasks");

            migrationBuilder.RenameColumn(
                name: "Priority Level",
                table: "Tasks",
                newName: "priority_levels");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tasks",
                table: "Tasks",
                column: "Id");
        }
    }
}
