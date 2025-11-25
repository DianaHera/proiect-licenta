using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROIECT_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddComentariu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Comentarii",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Continut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RetetaId = table.Column<int>(type: "int", nullable: true),
                    LectieId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comentarii", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comentarii_Lectii_LectieId",
                        column: x => x.LectieId,
                        principalTable: "Lectii",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Comentarii_Retete_RetetaId",
                        column: x => x.RetetaId,
                        principalTable: "Retete",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comentarii_LectieId",
                table: "Comentarii",
                column: "LectieId");

            migrationBuilder.CreateIndex(
                name: "IX_Comentarii_RetetaId",
                table: "Comentarii",
                column: "RetetaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comentarii");
        }
    }
}
