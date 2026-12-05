using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinaryClinicManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class RestrictVeterinarianDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Veterinarians_VeterinarianId",
                table: "Appointments");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Veterinarians_VeterinarianId",
                table: "Appointments",
                column: "VeterinarianId",
                principalTable: "Veterinarians",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Veterinarians_VeterinarianId",
                table: "Appointments");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Veterinarians_VeterinarianId",
                table: "Appointments",
                column: "VeterinarianId",
                principalTable: "Veterinarians",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
