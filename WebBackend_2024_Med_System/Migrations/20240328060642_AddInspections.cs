using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebBackend_2024_Med_System.Migrations
{
    /// <inheritdoc />
    public partial class AddInspections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiagnosisModel_InspectionModel_InspectionModelId",
                table: "DiagnosisModel");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionConsultationModel_InspectionModel_InspectionModel~",
                table: "InspectionConsultationModel");

            migrationBuilder.DropTable(
                name: "InspectionModel");

            migrationBuilder.CreateTable(
                name: "Inspections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Anamnesis = table.Column<string>(type: "text", nullable: false),
                    Complaints = table.Column<string>(type: "text", nullable: false),
                    Treatment = table.Column<string>(type: "text", nullable: false),
                    Conclusion = table.Column<int>(type: "integer", nullable: false),
                    NextVisitDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeathDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    BaseInspectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    PreviousInspectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inspections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inspections_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Inspections_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_DoctorId",
                table: "Inspections",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Inspections_PatientId",
                table: "Inspections",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiagnosisModel_Inspections_InspectionModelId",
                table: "DiagnosisModel",
                column: "InspectionModelId",
                principalTable: "Inspections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionConsultationModel_Inspections_InspectionModelId",
                table: "InspectionConsultationModel",
                column: "InspectionModelId",
                principalTable: "Inspections",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiagnosisModel_Inspections_InspectionModelId",
                table: "DiagnosisModel");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionConsultationModel_Inspections_InspectionModelId",
                table: "InspectionConsultationModel");

            migrationBuilder.DropTable(
                name: "Inspections");

            migrationBuilder.CreateTable(
                name: "InspectionModel",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uuid", nullable: false),
                    PatientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Anamnesis = table.Column<string>(type: "text", nullable: false),
                    BaseInspectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Complaints = table.Column<string>(type: "text", nullable: false),
                    Conclusion = table.Column<int>(type: "integer", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeathDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    NextVisitDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PreviousInspectionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Treatment = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InspectionModel", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InspectionModel_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InspectionModel_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InspectionModel_DoctorId",
                table: "InspectionModel",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_InspectionModel_PatientId",
                table: "InspectionModel",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_DiagnosisModel_InspectionModel_InspectionModelId",
                table: "DiagnosisModel",
                column: "InspectionModelId",
                principalTable: "InspectionModel",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionConsultationModel_InspectionModel_InspectionModel~",
                table: "InspectionConsultationModel",
                column: "InspectionModelId",
                principalTable: "InspectionModel",
                principalColumn: "Id");
        }
    }
}
