using Microsoft.EntityFrameworkCore.Migrations;

namespace NexaWorks.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Produits",
                columns: table => new
                {
                    IdProduit = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomProduit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produits", x => x.IdProduit);
                });

            migrationBuilder.CreateTable(
                name: "Systemes",
                columns: table => new
                {
                    IdSysteme = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomSysteme = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Systemes", x => x.IdSysteme);
                });

            migrationBuilder.CreateTable(
                name: "VersionsProduits",
                columns: table => new
                {
                    IdVersion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroVersion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdProduit = table.Column<int>(type: "int", nullable: false),
                    ProduitIdProduit = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionsProduits", x => x.IdVersion);
                    table.ForeignKey(
                        name: "FK_VersionsProduits_Produits_ProduitIdProduit",
                        column: x => x.ProduitIdProduit,
                        principalTable: "Produits",
                        principalColumn: "IdProduit",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    IdTicket = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateResolution = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Probleme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Resolution = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IdVersion = table.Column<int>(type: "int", nullable: false),
                    VersionProduitIdVersion = table.Column<int>(type: "int", nullable: false),
                    IdSysteme = table.Column<int>(type: "int", nullable: false),
                    SystemeIdSysteme = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.IdTicket);
                    table.ForeignKey(
                        name: "FK_Tickets_Systemes_SystemeIdSysteme",
                        column: x => x.SystemeIdSysteme,
                        principalTable: "Systemes",
                        principalColumn: "IdSysteme",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tickets_VersionsProduits_VersionProduitIdVersion",
                        column: x => x.VersionProduitIdVersion,
                        principalTable: "VersionsProduits",
                        principalColumn: "IdVersion",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VersionsSystemes",
                columns: table => new
                {
                    SystemesIdSysteme = table.Column<int>(type: "int", nullable: false),
                    VersionsIdVersion = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VersionsSystemes", x => new { x.SystemesIdSysteme, x.VersionsIdVersion });
                    table.ForeignKey(
                        name: "FK_VersionsSystemes_Systemes_SystemesIdSysteme",
                        column: x => x.SystemesIdSysteme,
                        principalTable: "Systemes",
                        principalColumn: "IdSysteme",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_VersionsSystemes_VersionsProduits_VersionsIdVersion",
                        column: x => x.VersionsIdVersion,
                        principalTable: "VersionsProduits",
                        principalColumn: "IdVersion",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_SystemeIdSysteme",
                table: "Tickets",
                column: "SystemeIdSysteme");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_VersionProduitIdVersion",
                table: "Tickets",
                column: "VersionProduitIdVersion");

            migrationBuilder.CreateIndex(
                name: "IX_VersionsProduits_ProduitIdProduit",
                table: "VersionsProduits",
                column: "ProduitIdProduit");

            migrationBuilder.CreateIndex(
                name: "IX_VersionsSystemes_VersionsIdVersion",
                table: "VersionsSystemes",
                column: "VersionsIdVersion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "VersionsSystemes");

            migrationBuilder.DropTable(
                name: "Systemes");

            migrationBuilder.DropTable(
                name: "VersionsProduits");

            migrationBuilder.DropTable(
                name: "Produits");
        }
    }
}
