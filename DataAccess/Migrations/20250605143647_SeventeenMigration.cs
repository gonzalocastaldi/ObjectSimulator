using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeventeenMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Interfaces_Classes_ClassId",
                table: "Interfaces");

            migrationBuilder.DropIndex(
                name: "IX_Interfaces_ClassId",
                table: "Interfaces");

            migrationBuilder.DropColumn(
                name: "ClassId",
                table: "Interfaces");
        }
    }
}
