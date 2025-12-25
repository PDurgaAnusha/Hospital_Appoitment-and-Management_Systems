using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalAppointment.Migrations
{
    /// <inheritdoc />
    public partial class shiva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MedicalHist_Doctors_DoctorId",
                table: "MedicalHist");

            migrationBuilder.DropForeignKey(
                name: "FK_MedicalHist_Patient_PatientId",
                table: "MedicalHist");

            migrationBuilder.DropForeignKey(
                name: "FK_Patient_User_UserId",
                table: "Patient");

            migrationBuilder.DropIndex(
                name: "IX_Patient_UserId",
                table: "Patient");

            migrationBuilder.DropIndex(
                name: "IX_MedicalHist_DoctorId",
                table: "MedicalHist");

            migrationBuilder.DropIndex(
                name: "IX_MedicalHist_PatientId",
                table: "MedicalHist");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_user_id",
                table: "Doctors",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_User_user_id",
                table: "Doctors",
                column: "user_id",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_User_user_id",
                table: "Doctors");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_user_id",
                table: "Doctors");

            migrationBuilder.CreateIndex(
                name: "IX_Patient_UserId",
                table: "Patient",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHist_DoctorId",
                table: "MedicalHist",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHist_PatientId",
                table: "MedicalHist",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalHist_Doctors_DoctorId",
                table: "MedicalHist",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "doctor_id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MedicalHist_Patient_PatientId",
                table: "MedicalHist",
                column: "PatientId",
                principalTable: "Patient",
                principalColumn: "PatientId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Patient_User_UserId",
                table: "Patient",
                column: "UserId",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
