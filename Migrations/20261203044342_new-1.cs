using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Migrations
{
    /// <inheritdoc />
    public partial class new1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wypozyczenia_Ksiazka_KsiazkaId",
                table: "Wypozyczenia");

            migrationBuilder.DropIndex(
                name: "IX_Wypozyczenia_KsiazkaId",
                table: "Wypozyczenia");

            migrationBuilder.RenameColumn(
                name: "KsiazkaId",
                table: "Wypozyczenia",
                newName: "EgzemplarzId");

            migrationBuilder.CreateTable(
                name: "Egzemplarz",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KsiazkaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Sygnatura = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Egzemplarz", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Egzemplarz_Ksiazka_KsiazkaId",
                        column: x => x.KsiazkaId,
                        principalTable: "Ksiazka",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Wypozyczenia_EgzemplarzId",
                table: "Wypozyczenia",
                column: "EgzemplarzId",
                unique: true,
                filter: "[DataZwrotu] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Egzemplarz_KsiazkaId",
                table: "Egzemplarz",
                column: "KsiazkaId");

            migrationBuilder.CreateIndex(
                name: "IX_Egzemplarz_Sygnatura",
                table: "Egzemplarz",
                column: "Sygnatura",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Wypozyczenia_Egzemplarz_EgzemplarzId",
                table: "Wypozyczenia",
                column: "EgzemplarzId",
                principalTable: "Egzemplarz",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Wypozyczenia_Egzemplarz_EgzemplarzId",
                table: "Wypozyczenia");

            migrationBuilder.DropTable(
                name: "Egzemplarz");

            migrationBuilder.DropIndex(
                name: "IX_Wypozyczenia_EgzemplarzId",
                table: "Wypozyczenia");

            migrationBuilder.RenameColumn(
                name: "EgzemplarzId",
                table: "Wypozyczenia",
                newName: "KsiazkaId");

            migrationBuilder.CreateIndex(
                name: "IX_Wypozyczenia_KsiazkaId",
                table: "Wypozyczenia",
                column: "KsiazkaId",
                unique: true,
                filter: "\"DataZwrotu\" IS NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Wypozyczenia_Ksiazka_KsiazkaId",
                table: "Wypozyczenia",
                column: "KsiazkaId",
                principalTable: "Ksiazka",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
