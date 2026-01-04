using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeeFocus.StudySessions.Migrations
{
    /// <inheritdoc />
    public partial class AddDurationGoalMinutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DurationGoalMinutes",
                table: "StudySessions",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DurationGoalMinutes",
                table: "StudySessions");
        }
    }
}
