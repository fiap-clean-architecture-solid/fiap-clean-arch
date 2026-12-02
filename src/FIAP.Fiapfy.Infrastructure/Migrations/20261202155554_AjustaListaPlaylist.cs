using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FIAP.Fiapfy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AjustaListaPlaylist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PlaylistIds",
                table: "Assinaturas",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlaylistIds",
                table: "Assinaturas");
        }
    }
}
