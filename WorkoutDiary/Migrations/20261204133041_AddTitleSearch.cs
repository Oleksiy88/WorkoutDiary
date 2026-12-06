using Microsoft.EntityFrameworkCore.Migrations;


#nullable disable


namespace WorkoutDiary.Migrations
{
    /// <inheritdoc />
    public partial class AddTitleSearch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TitleSearch",
                table: "Workouts",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE Workouts SET TitleSearch = lower(Title)");
        }


        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TitleSearch",
                table: "Workouts");
        }
    }
}