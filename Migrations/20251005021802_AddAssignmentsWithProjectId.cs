using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace si_project_new.Migrations
{
    /// <inheritdoc />
    public partial class AddAssignmentsWithProjectId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_ProjectActivities_ProjectActivityId",
                table: "Assignments");

            migrationBuilder.AlterColumn<int>(
                name: "ProjectActivityId",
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

            migrationBuilder.CreateIndex(
                name: "IX_Assignments_ProjectId",
                table: "Assignments",
                column: "ProjectId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_ProjectActivities_ProjectActivityId",
                table: "Assignments",
                column: "ProjectActivityId",
                principalTable: "ProjectActivities",
                principalColumn: "ProjectActivityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_Projects_ProjectId",
                table: "Assignments",
                column: "ProjectId",
                principalTable: "Projects",
                principalColumn: "ProjectId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_ProjectActivities_ProjectActivityId",
                table: "Assignments");

            migrationBuilder.DropForeignKey(
                name: "FK_Assignments_Projects_ProjectId",
                table: "Assignments");

            migrationBuilder.DropIndex(
                name: "IX_Assignments_ProjectId",
                table: "Assignments");

            migrationBuilder.DropColumn(
                name: "ProjectId",
                table: "Assignments");

            migrationBuilder.AlterColumn<int>(
                name: "ProjectActivityId",
                table: "Assignments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Assignments_ProjectActivities_ProjectActivityId",
                table: "Assignments",
                column: "ProjectActivityId",
                principalTable: "ProjectActivities",
                principalColumn: "ProjectActivityId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
