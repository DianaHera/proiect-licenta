using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodWorld.Migrations
{
    /// <inheritdoc />
    public partial class AddRecipeImg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagineUrl",
                table: "Retete",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagineUrl",
                table: "Retete");
        }
    }
}
