using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROIECT_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddFavorite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Favorite",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RetetaId = table.Column<int>(type: "int", nullable: true),
                    LectieId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorite", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorite_Lectii_LectieId",
                        column: x => x.LectieId,
                        principalTable: "Lectii",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Favorite_Retete_RetetaId",
                        column: x => x.RetetaId,
                        principalTable: "Retete",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Favorite_LectieId",
                table: "Favorite",
                column: "LectieId");

            migrationBuilder.CreateIndex(
                name: "IX_Favorite_RetetaId",
                table: "Favorite",
                column: "RetetaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Favorite");
        }
    }
}
