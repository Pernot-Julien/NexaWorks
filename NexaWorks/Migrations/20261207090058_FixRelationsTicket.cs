using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NexaWorks.Migrations
{
    /// <inheritdoc />
    public partial class FixRelationsTicket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Systemes_SystemeIdSysteme",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_VersionsProduits_VersionProduitIdVersion",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_SystemeIdSysteme",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_VersionProduitIdVersion",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "SystemeIdSysteme",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "VersionProduitIdVersion",
                table: "Tickets");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_IdSysteme",
                table: "Tickets",
                column: "IdSysteme");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_IdVersion",
                table: "Tickets",
                column: "IdVersion");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Systemes_IdSysteme",
                table: "Tickets",
                column: "IdSysteme",
                principalTable: "Systemes",
                principalColumn: "IdSysteme",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_VersionsProduits_IdVersion",
                table: "Tickets",
                column: "IdVersion",
                principalTable: "VersionsProduits",
                principalColumn: "IdVersion",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_Systemes_IdSysteme",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_VersionsProduits_IdVersion",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_IdSysteme",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_IdVersion",
                table: "Tickets");

            migrationBuilder.AddColumn<int>(
                name: "SystemeIdSysteme",
                table: "Tickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VersionProduitIdVersion",
                table: "Tickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_SystemeIdSysteme",
                table: "Tickets",
                column: "SystemeIdSysteme");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_VersionProduitIdVersion",
                table: "Tickets",
                column: "VersionProduitIdVersion");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_Systemes_SystemeIdSysteme",
                table: "Tickets",
                column: "SystemeIdSysteme",
                principalTable: "Systemes",
                principalColumn: "IdSysteme",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_VersionsProduits_VersionProduitIdVersion",
                table: "Tickets",
                column: "VersionProduitIdVersion",
                principalTable: "VersionsProduits",
                principalColumn: "IdVersion",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
