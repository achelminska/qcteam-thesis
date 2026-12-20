using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QCteam.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductBarcodeUniqueness : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_products_BarcodeCu",
                schema: "catalog",
                table: "products",
                column: "BarcodeCu",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_products_BarcodeTu",
                schema: "catalog",
                table: "products",
                column: "BarcodeTu",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_products_BarcodeCu",
                schema: "catalog",
                table: "products");

            migrationBuilder.DropIndex(
                name: "IX_products_BarcodeTu",
                schema: "catalog",
                table: "products");
        }
    }
}
