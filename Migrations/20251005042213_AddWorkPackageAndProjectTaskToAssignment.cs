using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace si_project_new.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkPackageAndProjectTaskToAssignment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProjectTaskId",
                table: "Assignments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WorkPackageId",
                table: "Assignments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_ProjectTaskId",
                table: "Assignments",
                column: "ProjectTaskId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_WorkPackageId",
                table: "Assignments",
                column: "WorkPackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_ProjectTasks_ProjectTaskId",
                table: "Assignments",
                column: "ProjectTaskId",
                principalTable: "ProjectTasks",
                principalColumn: "ProjectTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_WorkPackages_WorkPackageId",
                table: "Assignments",
                column: "WorkPackageId",
                principalTable: "WorkPackages",
                principalColumn: "WorkPackageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_ProjectTasks_ProjectTaskId",
                table: "Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_WorkPackages_WorkPackageId",
                table: "Assignments");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_ProjectTaskId",
                table: "Assignments");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_WorkPackageId",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "ProjectTaskId",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "WorkPackageId",
                table: "Assignments");
        }
    }
}
