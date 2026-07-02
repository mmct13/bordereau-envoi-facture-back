using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NumeroBordereaux.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bordereaux",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateEmissionBord = table.Column<DateOnly>(type: "date", nullable: true),
                    Emetteur = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntiteEmettriceBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeEntiteEmettriceBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DestinataireBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FonctionDestinataireBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategorieClient = table.Column<int>(type: "int", nullable: false),
                    ReferenceBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ObjetMissionBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MontantTtcBord = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MentionFinaliteBord = table.Column<int>(type: "int", nullable: false),
                    NomResponsableBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FonctionResponsableBord = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EtatBord = table.Column<int>(type: "int", nullable: false),
                    DateTransmissionBord = table.Column<DateOnly>(type: "date", nullable: true),
                    DateAccuseBord = table.Column<DateOnly>(type: "date", nullable: true),
                    DateCloture = table.Column<DateOnly>(type: "date", nullable: true),
                    DateArchive = table.Column<DateOnly>(type: "date", nullable: true),
                    QrCodeData = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observations = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bordereaux", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NomEntreprise = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdCategorie = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Entites",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CodeEnt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LibelleEnt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PoleEnt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entites", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Journal",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Horodatage = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Agent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MatriculeAgent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeEntite = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    NumeroBordereau = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StatutAvant = table.Column<int>(type: "int", nullable: true),
                    StatutApres = table.Column<int>(type: "int", nullable: true),
                    AdresseIP = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MotifRejet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommentaireRejet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TailleOctets = table.Column<long>(type: "bigint", nullable: true),
                    TypeMime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HashSha256 = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Journal", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SequencesNumerotation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodeEntite = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    DerniereValeur = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SequencesNumerotation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Matricule = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Login = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Profil = table.Column<int>(type: "int", nullable: false),
                    Entite = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeEntite = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DerniereConnexion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MotDePasseHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodeService = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LibelleService = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CodeDepartement = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LibelleDepartement = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefreshTokenExpiry = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SessionStartedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PiecesTransmises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPiece = table.Column<int>(type: "int", nullable: false),
                    NomPie = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NbExemplaires = table.Column<int>(type: "int", nullable: false),
                    ObservationsPie = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TitreDocumentPie = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TailleOctets = table.Column<long>(type: "bigint", nullable: true),
                    TypeMime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HashSha256 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CheminFichier = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContenuFichier = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    BordereauId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PiecesTransmises", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PiecesTransmises_Bordereaux_BordereauId",
                        column: x => x.BordereauId,
                        principalTable: "Bordereaux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PiecesTransmises_BordereauId",
                table: "PiecesTransmises",
                column: "BordereauId");

            migrationBuilder.CreateIndex(
                name: "IX_SequencesNumerotation_CodeEntite_Annee",
                table: "SequencesNumerotation",
                columns: new[] { "CodeEntite", "Annee" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_Email",
                table: "Utilisateurs",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_Matricule",
                table: "Utilisateurs",
                column: "Matricule",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Entites");

            migrationBuilder.DropTable(
                name: "Journal");

            migrationBuilder.DropTable(
                name: "PiecesTransmises");

            migrationBuilder.DropTable(
                name: "SequencesNumerotation");

            migrationBuilder.DropTable(
                name: "Utilisateurs");

            migrationBuilder.DropTable(
                name: "Bordereaux");
        }
    }
}
