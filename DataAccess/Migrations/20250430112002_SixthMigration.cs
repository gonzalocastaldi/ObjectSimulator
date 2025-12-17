using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SixthMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_ClassId",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_ClassId1",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_TypeId",
                table: "Attributes");

            migrationBuilder.DropIndex(
                name: "IX_Attributes_ClassId1",
                table: "Attributes");

            migrationBuilder.DropColumn(
                name: "ClassId1",
                table: "Attributes");

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_ClassId",
                table: "Attributes",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_TypeId",
                table: "Attributes",
                column: "TypeId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_ClassId",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_TypeId",
                table: "Attributes");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassId1",
                table: "Attributes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Attributes_ClassId1",
                table: "Attributes",
                column: "ClassId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_ClassId",
                table: "Attributes",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_ClassId1",
                table: "Attributes",
                column: "ClassId1",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_TypeId",
                table: "Attributes",
                column: "TypeId",
                principalTable: "Classes",
                principalColumn: "Id");
        }
    }
}
