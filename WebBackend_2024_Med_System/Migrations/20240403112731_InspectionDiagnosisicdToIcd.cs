using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBackend_2024_Med_System.Migrations
{
    /// <inheritdoc />
    public partial class InspectionDiagnosisicdToIcd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Doctors_AuthorId",
                table: "Comments");

            migrationBuilder.RenameColumn(
                name: "icdDiagnosisId",
                table: "InspectionDiagnoses",
                newName: "IcdDiagnosisId");

            migrationBuilder.AlterColumn<Guid>(
                name: "AuthorId",
                table: "Comments",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Doctors_AuthorId",
                table: "Comments",
                column: "AuthorId",
                principalTable: "Doctors",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Doctors_AuthorId",
                table: "Comments");

            migrationBuilder.RenameColumn(
                name: "IcdDiagnosisId",
                table: "InspectionDiagnoses",
                newName: "icdDiagnosisId");

            migrationBuilder.AlterColumn<Guid>(
                name: "AuthorId",
                table: "Comments",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Doctors_AuthorId",
                table: "Comments",
                column: "AuthorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
