using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mawared.Migrations
{
    /// <inheritdoc />
    public partial class updateregistrationname : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CommercialRegistrationName",
                table: "Registrations",
                newName: "CommercialRegistrationNameAr");

            migrationBuilder.AddColumn<string>(
                name: "CommercialRegistrationNameEn",
                table: "Registrations",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CommercialRegistrationNameEn",
                table: "Registrations");

            migrationBuilder.RenameColumn(
                name: "CommercialRegistrationNameAr",
                table: "Registrations",
                newName: "CommercialRegistrationName");
        }
    }
}
