using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyBookingTool.Migrations
{
    /// <inheritdoc />
    public partial class RenameRoomProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Area",
                table: "room",
                newName: "RoomNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RoomNumber",
                table: "room",
                newName: "Area");
        }
    }
}
