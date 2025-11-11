using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NearDupFinder.Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class ModificoRelacionItemCluster2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Clusters_ClusterId",
                table: "Items");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Clusters_ClusterId",
                table: "Items",
                column: "ClusterId",
                principalTable: "Clusters",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Items_Clusters_ClusterId",
                table: "Items");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Clusters_ClusterId",
                table: "Items",
                column: "ClusterId",
                principalTable: "Clusters",
                principalColumn: "Id");
        }
    }
}
