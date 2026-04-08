using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodWorld.Migrations
{
    /// <inheritdoc />
    public partial class ShoppingListUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Ingredient",
                table: "ShoppingItems",
                newName: "Unitate");

            migrationBuilder.AddColumn<int>(
                name: "Cantitate",
                table: "ShoppingItems",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "NumeIngredient",
                table: "ShoppingItems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cantitate",
                table: "ShoppingItems");

            migrationBuilder.DropColumn(
                name: "NumeIngredient",
                table: "ShoppingItems");

            migrationBuilder.RenameColumn(
                name: "Unitate",
                table: "ShoppingItems",
                newName: "Ingredient");
        }
    }
}
