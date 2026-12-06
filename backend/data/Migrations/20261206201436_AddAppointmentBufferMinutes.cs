using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PeluAR.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentBufferMinutes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "buffer_minutes",
                table: "appointments",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "buffer_minutes",
                table: "appointments");
        }
    }
}
