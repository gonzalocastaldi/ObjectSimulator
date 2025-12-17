using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class NineteenMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "InstanceId",
                table: "Variables",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InstanceId",
                table: "Parameters",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InstanceId",
                table: "Attributes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Variables_InstanceId",
                table: "Variables",
                column: "InstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Parameters_InstanceId",
                table: "Parameters",
                column: "InstanceId");

            migrationBuilder.CreateIndex(
                name: "IX_Attributes_InstanceId",
                table: "Attributes",
                column: "InstanceId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_InstanceId",
                table: "Attributes",
                column: "InstanceId",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Parameters_Classes_InstanceId",
                table: "Parameters",
                column: "InstanceId",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Variables_Classes_InstanceId",
                table: "Variables",
                column: "InstanceId",
                principalTable: "Classes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_InstanceId",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Parameters_Classes_InstanceId",
                table: "Parameters");

            migrationBuilder.DropForeignKey(
                name: "FK_Variables_Classes_InstanceId",
                table: "Variables");

            migrationBuilder.DropIndex(
                name: "IX_Variables_InstanceId",
                table: "Variables");

            migrationBuilder.DropIndex(
                name: "IX_Parameters_InstanceId",
                table: "Parameters");

            migrationBuilder.DropIndex(
                name: "IX_Attributes_InstanceId",
                table: "Attributes");

            migrationBuilder.DropColumn(
                name: "InstanceId",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "InstanceId",
                table: "Parameters");

            migrationBuilder.DropColumn(
                name: "InstanceId",
                table: "Attributes");
        }
    }
}
