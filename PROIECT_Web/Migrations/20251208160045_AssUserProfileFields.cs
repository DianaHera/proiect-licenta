using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodWorld.Migrations
{
    /// <inheritdoc />
    public partial class AssUserProfileFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comentarii_Comentarii_ParentCommentId",
                table: "Comentarii");

            migrationBuilder.DropIndex(
                name: "IX_Comentarii_ParentCommentId",
                table: "Comentarii");

            migrationBuilder.DropColumn(
                name: "ParentCommentId",
                table: "Comentarii");

            migrationBuilder.DropColumn(
                name: "UserMentionedId",
                table: "Comentarii");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Retete",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Lectii",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Bio",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisplayName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Retete_UserId",
                table: "Retete",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Lectii_UserId",
                table: "Lectii",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lectii_AspNetUsers_UserId",
                table: "Lectii",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Retete_AspNetUsers_UserId",
                table: "Retete",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lectii_AspNetUsers_UserId",
                table: "Lectii");

            migrationBuilder.DropForeignKey(
                name: "FK_Retete_AspNetUsers_UserId",
                table: "Retete");

            migrationBuilder.DropIndex(
                name: "IX_Retete_UserId",
                table: "Retete");

            migrationBuilder.DropIndex(
                name: "IX_Lectii_UserId",
                table: "Lectii");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Retete");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Lectii");

            migrationBuilder.DropColumn(
                name: "Bio",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "DisplayName",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<int>(
                name: "ParentCommentId",
                table: "Comentarii",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserMentionedId",
                table: "Comentarii",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comentarii_ParentCommentId",
                table: "Comentarii",
                column: "ParentCommentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comentarii_Comentarii_ParentCommentId",
                table: "Comentarii",
                column: "ParentCommentId",
                principalTable: "Comentarii",
                principalColumn: "Id");
        }
    }
}
