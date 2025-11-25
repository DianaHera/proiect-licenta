using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROIECT_Web.Migrations
{
    /// <inheritdoc />
    public partial class RatingInitial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ratinguri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RetetaId = table.Column<int>(type: "int", nullable: true),
                    LectieId = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Valoare = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratinguri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ratinguri_Lectii_LectieId",
                        column: x => x.LectieId,
                        principalTable: "Lectii",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Ratinguri_Retete_RetetaId",
                        column: x => x.RetetaId,
                        principalTable: "Retete",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ratinguri_LectieId",
                table: "Ratinguri",
                column: "LectieId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratinguri_RetetaId",
                table: "Ratinguri",
                column: "RetetaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ratinguri");
        }
    }
}
