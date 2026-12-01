using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IronHouse.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToWorkoutLog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutLogs_AspNetUsers_ApplicationUserId",
                table: "WorkoutLogs");

            migrationBuilder.DropIndex(
                name: "IX_WorkoutLogs_ApplicationUserId",
                table: "WorkoutLogs");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "WorkoutLogs");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "WorkoutLogs",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutLogs_UserId",
                table: "WorkoutLogs",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutLogs_AspNetUsers_UserId",
                table: "WorkoutLogs",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutLogs_AspNetUsers_UserId",
                table: "WorkoutLogs");

            migrationBuilder.DropIndex(
                name: "IX_WorkoutLogs_UserId",
                table: "WorkoutLogs");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "WorkoutLogs");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "WorkoutLogs",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutLogs_ApplicationUserId",
                table: "WorkoutLogs",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutLogs_AspNetUsers_ApplicationUserId",
                table: "WorkoutLogs",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
