using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ThirdMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_TypeId",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Classes_Classes_ParentClassId",
                table: "Classes");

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

            migrationBuilder.AddColumn<Guid>(
                name: "MethodId1",
                table: "Parameters",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Attributes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassId1",
                table: "Attributes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Variables_MethodId1",
                table: "Variables",
                column: "MethodId1");

            migrationBuilder.CreateIndex(
                name: "IX_Parameters_MethodId1",
                table: "Parameters",
                column: "MethodId1");

            migrationBuilder.CreateIndex(
                name: "IX_Attributes_ClassId1",
                table: "Attributes",
                column: "ClassId1");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_Classes_ParentClassId",
                table: "Classes",
                column: "ParentClassId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Parameters_Methods_MethodId1",
                table: "Parameters",
                column: "MethodId1",
                principalTable: "Methods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Variables_Methods_MethodId1",
                table: "Variables",
                column: "MethodId1",
                principalTable: "Methods",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_ClassId1",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_TypeId",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Classes_Classes_ParentClassId",
                table: "Classes");

            migrationBuilder.DropForeignKey(
                name: "FK_Parameters_Methods_MethodId1",
                table: "Parameters");

            migrationBuilder.DropForeignKey(
                name: "FK_Variables_Methods_MethodId1",
                table: "Variables");

            migrationBuilder.DropIndex(
                name: "IX_Variables_MethodId1",
                table: "Variables");

            migrationBuilder.DropIndex(
                name: "IX_Parameters_MethodId1",
                table: "Parameters");

            migrationBuilder.DropIndex(
                name: "IX_Attributes_ClassId1",
                table: "Attributes");

            migrationBuilder.DropColumn(
                name: "AccessModifier",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "MethodId1",
                table: "Variables");

            migrationBuilder.DropColumn(
                name: "MethodId1",
                table: "Parameters");

            migrationBuilder.DropColumn(
                name: "ClassId1",
                table: "Attributes");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Attributes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_TypeId",
                table: "Attributes",
                column: "TypeId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Classes_Classes_ParentClassId",
                table: "Classes",
                column: "ParentClassId",
                principalTable: "Classes",
                principalColumn: "Id");
        }
    }
}
