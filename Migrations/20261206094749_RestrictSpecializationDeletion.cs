using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinaryClinicManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class RestrictSpecializationDeletion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VeterinarianSpecializations_Specializations_SpecializationId",
                table: "VeterinarianSpecializations");

            migrationBuilder.AddForeignKey(
                name: "FK_VeterinarianSpecializations_Specializations_SpecializationId",
                table: "VeterinarianSpecializations",
                column: "SpecializationId",
                principalTable: "Specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VeterinarianSpecializations_Specializations_SpecializationId",
                table: "VeterinarianSpecializations");

            migrationBuilder.AddForeignKey(
                name: "FK_VeterinarianSpecializations_Specializations_SpecializationId",
                table: "VeterinarianSpecializations",
                column: "SpecializationId",
                principalTable: "Specializations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
