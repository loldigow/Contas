using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewSqlLiteDB.Migrations
{
    /// <inheritdoc />
    public partial class flagBaixado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Baixado",
                table: "Lancamento",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Baixado",
                table: "Lancamento");
        }
    }
}
