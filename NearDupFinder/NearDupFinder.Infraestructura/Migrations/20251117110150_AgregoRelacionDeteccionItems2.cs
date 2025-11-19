using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NearDupFinder.Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class AgregoRelacionDeteccionItems2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
          
            migrationBuilder.AddForeignKey(
                name: "FK_Detecciones_Items_ItemAId",
                table: "Detecciones",
                column: "ItemAId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Detecciones_Items_ItemBId",
                table: "Detecciones",
                column: "ItemBId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Detecciones_Items_ItemAId",
                table: "Detecciones");

            migrationBuilder.DropForeignKey(
                name: "FK_Detecciones_Items_ItemBId",
                table: "Detecciones");

            migrationBuilder.AddForeignKey(
                name: "FK_Detecciones_Items_ItemAId",
                table: "Detecciones",
                column: "ItemAId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Detecciones_Items_ItemBId",
                table: "Detecciones",
                column: "ItemBId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
