using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PeluAR.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueActiveAppointmentStart : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_appointments_professional_id_start_at",
                table: "appointments");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_professional_id_start_at",
                table: "appointments",
                columns: new[] { "professional_id", "start_at" },
                unique: true,
                filter: "\"status\" IN ('Scheduled', 'Confirmed', 'Attended')");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_appointments_professional_id_start_at",
                table: "appointments");

            migrationBuilder.CreateIndex(
                name: "ix_appointments_professional_id_start_at",
                table: "appointments",
                columns: new[] { "professional_id", "start_at" });
        }
    }
}
