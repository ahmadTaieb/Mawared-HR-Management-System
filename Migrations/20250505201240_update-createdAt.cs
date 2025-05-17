using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mawared.Migrations
{
    /// <inheritdoc />
    public partial class updatecreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CeatedAt",
                table: "Locations",
                newName: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Locations",
                newName: "CeatedAt");
        }
    }
}
