using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodWorld.Migrations
{
    /// <inheritdoc />
    public partial class AddBoolCumparat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Cumparat",
                table: "ShoppingItems",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cumparat",
                table: "ShoppingItems");
        }
    }
}
