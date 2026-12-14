using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PeluAR.Data.SqliteNext
{
    /// <inheritdoc />
    public partial class AddServicePhotoUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "photo_url",
                table: "services",
                type: "TEXT",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "photo_url",
                table: "services");
        }
    }
}
