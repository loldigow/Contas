using Core.Models;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewSqlLiteDB.Migrations
{
    /// <inheritdoc />
    public partial class _190820261936 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        { 
            migrationBuilder.CreateTable(
                name: "Moeda",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", maxLength: 36, nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Sigla = table.Column<string>(type: "TEXT", nullable: false),
                    Simbolo = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Moeda", x => x.Id);
                }); 

            var moedaId = Guid.NewGuid().ToString(); 

            migrationBuilder.InsertData(
            table: "Moeda",
            columns: new[] { "Id", "Name", "Sigla", "Simbolo" },
            values: new object[]
            {
                    moedaId,
                    "Real",
                    "BRL",
                    "R$"
            }); 

            migrationBuilder.AddColumn<string>(
                name: "MoedaID",
                table: "Lancamento",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
             
            migrationBuilder.Sql($@"
                                    UPDATE Lancamento
                                    SET MoedaID = '{moedaId}'
                                    WHERE MoedaID IS NULL;
                                ");

            migrationBuilder.AddColumn<string>(
                name: "MoedaId",
                table: "Baixa",
                type: "TEXT",
                maxLength: 36,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql($@"
                                    UPDATE BAIXA
                                    SET MoedaID = '{moedaId}'
                                    WHERE MoedaID IS NULL;
                                ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Moeda");

            migrationBuilder.DropColumn(
                name: "MoedaID",
                table: "Lancamento");

            migrationBuilder.DropColumn(
                name: "MoedaId",
                table: "Baixa");
        }
    }
}
