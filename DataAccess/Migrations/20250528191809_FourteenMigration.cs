using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class FourteenMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_ClassId",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Methods_Classes_ClassId",
                table: "Methods");

            migrationBuilder.DropForeignKey(
                name: "FK_Parameters_Methods_MethodId",
                table: "Parameters");

            migrationBuilder.DropForeignKey(
                name: "FK_Variables_Methods_MethodId",
                table: "Variables");

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_ClassId",
                table: "Attributes",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Methods_Classes_ClassId",
                table: "Methods",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Parameters_Methods_MethodId",
                table: "Parameters",
                column: "MethodId",
                principalTable: "Methods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Variables_Methods_MethodId",
                table: "Variables",
                column: "MethodId",
                principalTable: "Methods",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attributes_Classes_ClassId",
                table: "Attributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Methods_Classes_ClassId",
                table: "Methods");

            migrationBuilder.DropForeignKey(
                name: "FK_Parameters_Methods_MethodId",
                table: "Parameters");

            migrationBuilder.DropForeignKey(
                name: "FK_Variables_Methods_MethodId",
                table: "Variables");

            migrationBuilder.AddForeignKey(
                name: "FK_Attributes_Classes_ClassId",
                table: "Attributes",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Methods_Classes_ClassId",
                table: "Methods",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Parameters_Methods_MethodId",
                table: "Parameters",
                column: "MethodId",
                principalTable: "Methods",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Variables_Methods_MethodId",
                table: "Variables",
                column: "MethodId",
                principalTable: "Methods",
                principalColumn: "Id");
        }
    }
}
