using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class EigthMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Methods_Methods_MethodId",
                table: "Methods");

            migrationBuilder.DropIndex(
                name: "IX_Methods_MethodId",
                table: "Methods");

            migrationBuilder.DropColumn(
                name: "MethodId",
                table: "Methods");

            migrationBuilder.CreateTable(
                name: "MethodInvocation",
                columns: table => new
                {
                    InvokedMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InvokerMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MethodInvocation", x => new { x.InvokedMethodId, x.InvokerMethodId });
                    table.ForeignKey(
                        name: "FK_MethodInvocation_Methods_InvokedMethodId",
                        column: x => x.InvokedMethodId,
                        principalTable: "Methods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MethodInvocation_Methods_InvokerMethodId",
                        column: x => x.InvokerMethodId,
                        principalTable: "Methods",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MethodInvocation_InvokerMethodId",
                table: "MethodInvocation",
                column: "InvokerMethodId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MethodInvocation");

            migrationBuilder.AddColumn<Guid>(
                name: "MethodId",
                table: "Methods",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Methods_MethodId",
                table: "Methods",
                column: "MethodId");

            migrationBuilder.AddForeignKey(
                name: "FK_Methods_Methods_MethodId",
                table: "Methods",
                column: "MethodId",
                principalTable: "Methods",
                principalColumn: "Id");
        }
    }
}
