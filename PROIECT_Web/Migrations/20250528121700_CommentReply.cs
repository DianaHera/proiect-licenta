using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROIECT_Web.Migrations
{
    /// <inheritdoc />
    public partial class CommentReply : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
