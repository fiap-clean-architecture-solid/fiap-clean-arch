using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FIAP.Fiapfy.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CorrigePlaylistIdsNulos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE \"Assinaturas\" SET \"PlaylistIds\" = '' WHERE \"PlaylistIds\" IS NULL;");

            migrationBuilder.AlterColumn<string>(
                name: "PlaylistIds",
                table: "Assinaturas",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PlaylistIds",
                table: "Assinaturas",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");
        }
    }
}
