using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyBookingTool.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToReservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "reservation",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_reservation_UserId",
                table: "reservation",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_reservation_AspNetUsers_UserId",
                table: "reservation",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_reservation_AspNetUsers_UserId",
                table: "reservation");

            migrationBuilder.DropIndex(
                name: "IX_reservation_UserId",
                table: "reservation");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "reservation");
        }
    }
}
