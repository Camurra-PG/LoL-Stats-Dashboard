using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LolStats.Migrations
{
    /// <inheritdoc />
    public partial class RenamePuuidColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PuuId",
                table: "Participants",
                newName: "Puuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Puuid",
                table: "Participants",
                newName: "PuuId");
        }
    }
}
