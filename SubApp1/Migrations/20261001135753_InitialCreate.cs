using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyBookingTool.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "room",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Area = table.Column<string>(type: "TEXT", nullable: false),
                    Building = table.Column<string>(type: "TEXT", nullable: false),
                    Capacity = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_room", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "reservation",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    roomId = table.Column<int>(type: "INTEGER", nullable: false),
                    reservationDate = table.Column<int>(type: "INTEGER", nullable: false),
                    startTime = table.Column<int>(type: "INTEGER", nullable: false),
                    endTime = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reservation", x => x.id);
                    table.CheckConstraint("CK_reservation_endTime_range", "endTime > 0 AND endTime <= 1440");
                    table.CheckConstraint("CK_reservation_startTime", "startTime < endTime");
                    table.CheckConstraint("CK_reservation_startTime_range", "startTime >= 0 AND startTime <= 1440");
                    table.ForeignKey(
                        name: "FK_reservation_room_roomId",
                        column: x => x.roomId,
                        principalTable: "room",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_reservation_roomId",
                table: "reservation",
                column: "roomId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reservation");

            migrationBuilder.DropTable(
                name: "room");
        }
    }
}
