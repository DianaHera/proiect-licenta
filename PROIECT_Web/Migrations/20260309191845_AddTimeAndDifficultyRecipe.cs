using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodWorld.Migrations
{
    /// <inheritdoc />
    public partial class AddTimeAndDifficultyRecipe : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Dificultate",
                table: "Retete",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DurataMinute",
                table: "Retete",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Dificultate",
                table: "Retete");

            migrationBuilder.DropColumn(
                name: "DurataMinute",
                table: "Retete");
        }
    }
}
