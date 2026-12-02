using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace MadameChic_Blazor.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarParcelamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IntervaloDias",
                table: "Vendas",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.AddColumn<int>(
                name: "NumeroParcelas",
                table: "Vendas",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "PrimeiroVencimento",
                table: "Vendas",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(2000, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ParcelaId",
                table: "Recebimentos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Parcelas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    VendaId = table.Column<int>(type: "int", nullable: false),
                    Numero = table.Column<int>(type: "int", nullable: false),
                    Valor = table.Column<decimal>(type: "decimal(13,2)", precision: 13, scale: 2, nullable: false),
                    Vencimento = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parcelas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Parcelas_Vendas_VendaId",
                        column: x => x.VendaId,
                        principalTable: "Vendas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            // Preserva pagamentos existentes e os associa a uma parcela única por venda.
            migrationBuilder.Sql("UPDATE `Vendas` SET `PrimeiroVencimento` = DATE(`DataVenda`);");
            migrationBuilder.Sql(@"
                INSERT INTO `Parcelas` (`VendaId`, `Numero`, `Valor`, `Vencimento`)
                SELECT `Id`, 1, `Quantidade` * `ValorUnitario`, DATE(`DataVenda`) FROM `Vendas`;");
            migrationBuilder.Sql(@"
                UPDATE `Recebimentos` r
                INNER JOIN `Parcelas` p ON p.`VendaId` = r.`VendaId` AND p.`Numero` = 1
                SET r.`ParcelaId` = p.`Id`;");

            migrationBuilder.CreateIndex(
                name: "IX_Recebimentos_ParcelaId",
                table: "Recebimentos",
                column: "ParcelaId");

            migrationBuilder.CreateIndex(
                name: "IX_Parcelas_VendaId_Numero",
                table: "Parcelas",
                columns: new[] { "VendaId", "Numero" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Recebimentos_Parcelas_ParcelaId",
                table: "Recebimentos",
                column: "ParcelaId",
                principalTable: "Parcelas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recebimentos_Parcelas_ParcelaId",
                table: "Recebimentos");

            migrationBuilder.DropTable(
                name: "Parcelas");

            migrationBuilder.DropIndex(
                name: "IX_Recebimentos_ParcelaId",
                table: "Recebimentos");

            migrationBuilder.DropColumn(
                name: "IntervaloDias",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "NumeroParcelas",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "PrimeiroVencimento",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "ParcelaId",
                table: "Recebimentos");
        }
    }
}
