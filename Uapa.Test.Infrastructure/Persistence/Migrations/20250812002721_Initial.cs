using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Uapa.Test.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PFT_TTIPO_DOMINIO",
                columns: table => new
                {
                    TIDO_CODIGO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TIDO_NOMBRE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TIDO_DESCRIPCION = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    TIDO_ESTADO = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFT_TTIPO_DOMINIO", x => x.TIDO_CODIGO);
                });

            migrationBuilder.CreateTable(
                name: "PFT_TDOMINIO",
                columns: table => new
                {
                    DOMI_CODIGO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DOMI_TIPO_DOMINIO = table.Column<int>(type: "int", nullable: false),
                    DOMI_CODIGO_LISTA = table.Column<int>(type: "int", nullable: true),
                    DOMI_ABREVIATURA = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DOMI_DESCRIPCION = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DOMI_ESTADO = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFT_TDOMINIO", x => x.DOMI_CODIGO);
                    table.ForeignKey(
                        name: "FK_TDOMINIO_TTIPO_DOMINIO",
                        column: x => x.DOMI_TIPO_DOMINIO,
                        principalTable: "PFT_TTIPO_DOMINIO",
                        principalColumn: "TIDO_CODIGO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PFT_TLUGAR",
                columns: table => new
                {
                    LUGA_CODIGO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LUGA_CODIGO_LISTA = table.Column<int>(type: "int", nullable: false),
                    LUGA_TIPO_LUGAR = table.Column<int>(type: "int", nullable: false),
                    LUGA_CODIGO_LUGAR = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    LUGA_DESCRIPCION = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    LUGA_ESTADO = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    LUGA_DEPENDE = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PFT_TLUGAR", x => x.LUGA_CODIGO);
                    table.ForeignKey(
                        name: "FK_TLUGAR_TDOMINIO_LISTA",
                        column: x => x.LUGA_CODIGO_LISTA,
                        principalTable: "PFT_TDOMINIO",
                        principalColumn: "DOMI_CODIGO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TLUGAR_TDOMINIO_TIPO",
                        column: x => x.LUGA_TIPO_LUGAR,
                        principalTable: "PFT_TDOMINIO",
                        principalColumn: "DOMI_CODIGO",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TLUGAR_TLUGAR_DEPENDE",
                        column: x => x.LUGA_DEPENDE,
                        principalTable: "PFT_TLUGAR",
                        principalColumn: "LUGA_CODIGO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PFT_TDOMINIO_DOMI_TIPO_DOMINIO",
                table: "PFT_TDOMINIO",
                column: "DOMI_TIPO_DOMINIO");

            migrationBuilder.CreateIndex(
                name: "IX_PFT_TLUGAR_LUGA_CODIGO_LISTA",
                table: "PFT_TLUGAR",
                column: "LUGA_CODIGO_LISTA");

            migrationBuilder.CreateIndex(
                name: "IX_PFT_TLUGAR_LUGA_DEPENDE",
                table: "PFT_TLUGAR",
                column: "LUGA_DEPENDE");

            migrationBuilder.CreateIndex(
                name: "IX_PFT_TLUGAR_LUGA_TIPO_LUGAR",
                table: "PFT_TLUGAR",
                column: "LUGA_TIPO_LUGAR");

            migrationBuilder.CreateIndex(
                name: "UX_TTIPO_DOMINIO_NOMBRE",
                table: "PFT_TTIPO_DOMINIO",
                column: "TIDO_NOMBRE",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PFT_TLUGAR");

            migrationBuilder.DropTable(
                name: "PFT_TDOMINIO");

            migrationBuilder.DropTable(
                name: "PFT_TTIPO_DOMINIO");
        }
    }
}
