using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elysium.Intelligence.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRecommendationPriorityAndScore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Priority",
                table: "Recommendations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Score",
                table: "Recommendations",
                type: "decimal(5,4)",
                precision: 5,
                scale: 4,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Priority",
                table: "Recommendations");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "Recommendations");
        }
    }
}
