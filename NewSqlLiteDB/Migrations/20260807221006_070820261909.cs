using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewSqlLiteDB.Migrations
{
    /// <inheritdoc />
    public partial class _070820261909 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CommandoID",
                table: "Lancamento",
                type: "TEXT",
                maxLength: 36,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommandoID",
                table: "Lancamento");
        }
    }
}
