using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NearDupFinder.Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class AgregoRelacionClusterUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Clusters_CatalogoId",
                table: "Clusters",
                column: "CatalogoId");

            migrationBuilder.CreateIndex(
                name: "IX_Clusters_CreadorId",
                table: "Clusters",
                column: "CreadorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_Catalogos_CatalogoId",
                table: "Clusters",
                column: "CatalogoId",
                principalTable: "Catalogos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Clusters_Usuarios_CreadorId",
                table: "Clusters",
                column: "CreadorId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_Catalogos_CatalogoId",
                table: "Clusters");

            migrationBuilder.DropForeignKey(
                name: "FK_Clusters_Usuarios_CreadorId",
                table: "Clusters");

            migrationBuilder.DropIndex(
                name: "IX_Clusters_CatalogoId",
                table: "Clusters");

            migrationBuilder.DropIndex(
                name: "IX_Clusters_CreadorId",
                table: "Clusters");
        }
    }
}
