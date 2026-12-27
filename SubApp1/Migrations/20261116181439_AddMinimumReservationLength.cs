using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyBookingTool.Migrations
{
    /// <inheritdoc />
    public partial class AddMinimumReservationLength : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_reservation_length",
                table: "reservation");

            migrationBuilder.AddCheckConstraint(
                name: "CK_reservation_length_max",
                table: "reservation",
                sql: "endTime - startTime <= 180");

            migrationBuilder.AddCheckConstraint(
                name: "CK_reservation_length_min",
                table: "reservation",
                sql: "endTime - startTime >= 30");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_reservation_length_max",
                table: "reservation");

            migrationBuilder.DropCheckConstraint(
                name: "CK_reservation_length_min",
                table: "reservation");

            migrationBuilder.AddCheckConstraint(
                name: "CK_reservation_length",
                table: "reservation",
                sql: "endTime - startTime <= 180");
        }
    }
}
