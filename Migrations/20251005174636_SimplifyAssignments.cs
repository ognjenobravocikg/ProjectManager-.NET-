using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace si_project_new.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_ProjectTasks_ProjectTaskId",
                table: "Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_Projects_ProjectId",
                table: "Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_WorkPackages_WorkPackageId",
                table: "Assignments");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_ProjectId",
                table: "Assignments");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_ProjectTaskId",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "ProjectTaskId",
                table: "Assignments");

            migrationBuilder.AlterColumn<int>(
                name: "WorkPackageId",
                table: "Assignments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_WorkPackages_WorkPackageId",
                table: "Assignments",
                column: "WorkPackageId",
                principalTable: "WorkPackages",
                principalColumn: "WorkPackageId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_WorkPackages_WorkPackageId",
                table: "Assignments");

            migrationBuilder.AlterColumn<int>(
                name: "WorkPackageId",
                table: "Assignments",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<int>(
                name: "ProjectId",
                table: "Assignments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ProjectTaskId",
                table: "Assignments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_ProjectId",
                table: "Assignments",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_ProjectTaskId",
                table: "Assignments",
                column: "ProjectTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_ProjectTasks_ProjectTaskId",
                table: "Assignments",
                column: "ProjectTaskId",
                principalTable: "ProjectTasks",
                principalColumn: "ProjectTaskId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Projects_ProjectId",
                table: "Assignments",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "ProjectId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_WorkPackages_WorkPackageId",
                table: "Assignments",
                column: "WorkPackageId",
                principalTable: "WorkPackages",
                principalColumn: "WorkPackageId");
        }
    }
}
