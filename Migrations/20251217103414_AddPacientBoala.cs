using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicinaFamilieMetrici.Migrations
{
    /// <inheritdoc />
    public partial class AddPacientBoala : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BoalaPacient",
                columns: table => new
                {
                    BoliId = table.Column<int>(type: "INTEGER", nullable: false),
                    PacientiId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoalaPacient", x => new { x.BoliId, x.PacientiId });
                    table.ForeignKey(
                        name: "FK_BoalaPacient_Boli_BoliId",
                        column: x => x.BoliId,
                        principalTable: "Boli",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BoalaPacient_Pacienti_PacientiId",
                        column: x => x.PacientiId,
                        principalTable: "Pacienti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BoalaPacient_PacientiId",
                table: "BoalaPacient",
                column: "PacientiId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BoalaPacient");
        }
    }
}
