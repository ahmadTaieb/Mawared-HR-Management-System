using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Mawared.Migrations
{
    /// <inheritdoc />
    public partial class updatebusinessUnit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "BusinessUnits",
                newName: "NameEn");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "BusinessUnits",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "BusinessUnits",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "BusinessUnits",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "BusinessUnits");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "BusinessUnits");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "BusinessUnits");

            migrationBuilder.RenameColumn(
                name: "NameEn",
                table: "BusinessUnits",
                newName: "Name");
        }
    }
}
