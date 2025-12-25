using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalAppointment.Migrations
{
    /// <inheritdoc />
    public partial class project : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_User_user_id",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_Rating_Doctors_DoctorId",
                table: "Rating");

            migrationBuilder.DropIndex(
                name: "IX_Rating_DoctorId",
                table: "Rating");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_user_id",
                table: "Doctors");

            migrationBuilder.AddColumn<string>(
                name: "ProfileImage",
                table: "Doctors",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfileImage",
                table: "Doctors");

            migrationBuilder.CreateIndex(
                name: "IX_Rating_DoctorId",
                table: "Rating",
                column: "DoctorId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_Rating_Doctors_DoctorId",
                table: "Rating",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "doctor_id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
