using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SixteenthMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Namespaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Namespaces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Namespaces_Namespaces_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Namespaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });
            
            migrationBuilder.CreateTable(
                name: "Interfaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InterfaceNamespaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ClassId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Interfaces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Interfaces_Namespaces_InterfaceNamespaceId",
                        column: x => x.InterfaceNamespaceId,
                        principalTable: "Namespaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Interfaces_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Interfaces_InterfaceNamespaceId",
                table: "Interfaces",
                column: "InterfaceNamespaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Interfaces_ClassId",
                table: "Interfaces",
                column: "ClassId");
        
            migrationBuilder.AddColumn<Guid>(
                name: "ClassNamespaceId",
                table: "Classes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsStatic",
                table: "Attributes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Classes_ClassNamespaceId",
                table: "Classes",
                column: "ClassNamespaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Namespaces_ParentId",
                table: "Namespaces",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_Namespaces_ClassNamespaceId",
                table: "Classes",
                column: "ClassNamespaceId",
                principalTable: "Namespaces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddColumn<Guid>(
                name: "InterfaceId",
                table: "Methods",
                type: "uniqueidentifier",
                nullable: true);
            
            migrationBuilder.AddForeignKey(
                name: "FK_Methods_Interfaces_InterfaceId",
                table: "Methods",
                column: "InterfaceId",
                principalTable: "Interfaces",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Interfaces");
            
            migrationBuilder.DropForeignKey(
                name: "FK_Classes_Namespaces_ClassNamespaceId",
                table: "Classes");

            migrationBuilder.DropForeignKey(
                name: "FK_Interfaces_Namespaces_InterfaceNamespaceId",
                table: "Interfaces");

            migrationBuilder.DropForeignKey(
                name: "FK_Methods_Interfaces_InterfaceId",
                table: "Methods");

            migrationBuilder.DropTable(
                name: "Namespaces");

            migrationBuilder.DropIndex(
                name: "IX_Classes_ClassNamespaceId",
                table: "Classes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Interfaces",
                table: "Interfaces");

            migrationBuilder.DropIndex(
                name: "IX_Interfaces_InterfaceNamespaceId",
                table: "Interfaces");

            migrationBuilder.DropColumn(
                name: "ClassNamespaceId",
                table: "Classes");

            migrationBuilder.DropColumn(
                name: "IsStatic",
                table: "Attributes");

            migrationBuilder.DropColumn(
                name: "InterfaceNamespaceId",
                table: "Interfaces");

            migrationBuilder.RenameTable(
                name: "Interfaces",
                newName: "Interface");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Interface",
                table: "Interface",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Methods_Interface_InterfaceId",
                table: "Methods",
                column: "InterfaceId",
                principalTable: "Interface",
                principalColumn: "Id");
        }
    }
}
