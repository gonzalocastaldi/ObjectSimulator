using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class NinthMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Parameters_Methods_MethodId1",
                table: "Parameters");

            migrationBuilder.DropIndex(
                name: "IX_Parameters_MethodId1",
                table: "Parameters");

            migrationBuilder.DropColumn(
                name: "MethodId1",
                table: "Parameters");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MethodId1",
                table: "Parameters",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Parameters_MethodId1",
                table: "Parameters",
                column: "MethodId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Parameters_Methods_MethodId1",
                table: "Parameters",
                column: "MethodId1",
                principalTable: "Methods",
                principalColumn: "Id");
        }
    }
}
