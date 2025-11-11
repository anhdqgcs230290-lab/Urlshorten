using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ELibrary.MVC.Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_UrlShortener_Features_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedById",
                table: "UrlMappings");

            migrationBuilder.AddColumn<int>(
                name: "ClickCount",
                table: "UrlMappings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastAccessedAt",
                table: "UrlMappings",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ClickCount",
                table: "UrlMappings");

            migrationBuilder.DropColumn(
                name: "LastAccessedAt",
                table: "UrlMappings");

            migrationBuilder.AddColumn<string>(
                name: "CreatedById",
                table: "UrlMappings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
