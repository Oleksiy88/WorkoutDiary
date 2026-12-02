using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkoutDiary.Migrations
{
    /// <inheritdoc />
    public partial class UniqueWorkoutTitleDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Workouts_Title_PerformedOn",
                table: "Workouts",
                columns: new[] { "Title", "PerformedOn" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Workouts_Title_PerformedOn",
                table: "Workouts");
        }
    }
}
