using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexaWorks.Migrations
{
    /// <inheritdoc />
    public partial class FixRelationProduitVersion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VersionsProduits_Produits_ProduitIdProduit",
                table: "VersionsProduits");

            migrationBuilder.DropIndex(
                name: "IX_VersionsProduits_ProduitIdProduit",
                table: "VersionsProduits");

            migrationBuilder.DropColumn(
                name: "ProduitIdProduit",
                table: "VersionsProduits");

            migrationBuilder.CreateIndex(
                name: "IX_VersionsProduits_IdProduit",
                table: "VersionsProduits",
                column: "IdProduit");

            migrationBuilder.AddForeignKey(
                name: "FK_VersionsProduits_Produits_IdProduit",
                table: "VersionsProduits",
                column: "IdProduit",
                principalTable: "Produits",
                principalColumn: "IdProduit",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VersionsProduits_Produits_IdProduit",
                table: "VersionsProduits");

            migrationBuilder.DropIndex(
                name: "IX_VersionsProduits_IdProduit",
                table: "VersionsProduits");

            migrationBuilder.AddColumn<int>(
                name: "ProduitIdProduit",
                table: "VersionsProduits",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_VersionsProduits_ProduitIdProduit",
                table: "VersionsProduits",
                column: "ProduitIdProduit");

            migrationBuilder.AddForeignKey(
                name: "FK_VersionsProduits_Produits_ProduitIdProduit",
                table: "VersionsProduits",
                column: "ProduitIdProduit",
                principalTable: "Produits",
                principalColumn: "IdProduit",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
