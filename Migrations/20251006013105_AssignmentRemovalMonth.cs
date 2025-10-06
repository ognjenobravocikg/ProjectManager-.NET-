using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace si_project_new.Migrations
{
    /// <inheritdoc />
    public partial class AssignmentRemovalMonth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Month",
                table: "Assignments");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Month",
                table: "Assignments",
                type: "TEXT",
                maxLength: 7,
                nullable: false,
                defaultValue: "");
        }
    }
}
