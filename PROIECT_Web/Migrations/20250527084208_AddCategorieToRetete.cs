using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROIECT_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCategorieToRetete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Categorie",
                table: "Retete",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Categorie",
                table: "Retete");
        }
    }
}
