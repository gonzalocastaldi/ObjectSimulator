using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class TenthMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Variables_Methods_MethodId1",
                table: "Variables");

            migrationBuilder.DropIndex(
                name: "IX_Variables_MethodId1",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "AccessModifier",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "MethodId1",
                table: "Variables");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccessModifier",
                table: "Variables",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "MethodId1",
                table: "Variables",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Variables_MethodId1",
                table: "Variables",
                column: "MethodId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Variables_Methods_MethodId1",
                table: "Variables",
                column: "MethodId1",
                principalTable: "Methods",
                principalColumn: "Id");
        }
    }
}
