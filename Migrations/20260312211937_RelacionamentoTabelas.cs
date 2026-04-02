using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocadoraMVC.Migrations
{
    /// <inheritdoc />
    public partial class RelacionamentoTabelas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FilmeLocacao_Locacoes_LocacaoId",
                table: "FilmeLocacao");

            migrationBuilder.DropForeignKey(
                name: "FK_Locacoes_Clientes_ClienteId",
                table: "Locacoes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Locacoes",
                table: "Locacoes");

            migrationBuilder.RenameTable(
                name: "Locacoes",
                newName: "Locacao");

            migrationBuilder.RenameColumn(
                name: "LocacaoId",
                table: "FilmeLocacao",
                newName: "LocacoesId");

            migrationBuilder.RenameIndex(
                name: "IX_FilmeLocacao_LocacaoId",
                table: "FilmeLocacao",
                newName: "IX_FilmeLocacao_LocacoesId");

            migrationBuilder.RenameIndex(
                name: "IX_Locacoes_ClienteId",
                table: "Locacao",
                newName: "IX_Locacao_ClienteId");

            migrationBuilder.AlterColumn<decimal>(
                name: "Aluguel",
                table: "Filmes",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Locacao",
                table: "Locacao",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FilmeLocacao_Locacao_LocacoesId",
                table: "FilmeLocacao",
                column: "LocacoesId",
                principalTable: "Locacao",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Locacao_Clientes_ClienteId",
                table: "Locacao",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FilmeLocacao_Locacao_LocacoesId",
                table: "FilmeLocacao");

            migrationBuilder.DropForeignKey(
                name: "FK_Locacao_Clientes_ClienteId",
                table: "Locacao");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Locacao",
                table: "Locacao");

            migrationBuilder.RenameTable(
                name: "Locacao",
                newName: "Locacoes");

            migrationBuilder.RenameColumn(
                name: "LocacoesId",
                table: "FilmeLocacao",
                newName: "LocacaoId");

            migrationBuilder.RenameIndex(
                name: "IX_FilmeLocacao_LocacoesId",
                table: "FilmeLocacao",
                newName: "IX_FilmeLocacao_LocacaoId");

            migrationBuilder.RenameIndex(
                name: "IX_Locacao_ClienteId",
                table: "Locacoes",
                newName: "IX_Locacoes_ClienteId");

            migrationBuilder.AlterColumn<string>(
                name: "Aluguel",
                table: "Filmes",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Locacoes",
                table: "Locacoes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_FilmeLocacao_Locacoes_LocacaoId",
                table: "FilmeLocacao",
                column: "LocacaoId",
                principalTable: "Locacoes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Locacoes_Clientes_ClienteId",
                table: "Locacoes",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
