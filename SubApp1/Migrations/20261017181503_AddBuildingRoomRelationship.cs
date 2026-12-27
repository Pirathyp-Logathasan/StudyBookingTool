using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyBookingTool.Migrations
{
    /// <inheritdoc />
    public partial class AddBuildingRoomRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "building",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_building", x => x.id);
                });

                migrationBuilder.InsertData(
                    table: "building",
                    columns: new [] {"id", "Name"},
                    values: new object[] {1, "Default Building" });

            migrationBuilder.DropColumn(
                name: "Building",
                table: "room");

            migrationBuilder.AddColumn<int>(
                name: "BuildingId",
                table: "room",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "attribute",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attribute", x => x.id);
                });

            

            migrationBuilder.CreateTable(
                name: "AttributeRoom",
                columns: table => new
                {
                    AttributesId = table.Column<int>(type: "INTEGER", nullable: false),
                    RoomsRoomId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeRoom", x => new { x.AttributesId, x.RoomsRoomId });
                    table.ForeignKey(
                        name: "FK_AttributeRoom_attribute_AttributesId",
                        column: x => x.AttributesId,
                        principalTable: "attribute",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AttributeRoom_room_RoomsRoomId",
                        column: x => x.RoomsRoomId,
                        principalTable: "room",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_room_BuildingId",
                table: "room",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeRoom_RoomsRoomId",
                table: "AttributeRoom",
                column: "RoomsRoomId");

            migrationBuilder.AddForeignKey(
                name: "FK_room_building_BuildingId",
                table: "room",
                column: "BuildingId",
                principalTable: "building",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_room_building_BuildingId",
                table: "room");

            migrationBuilder.DropTable(
                name: "AttributeRoom");

            migrationBuilder.DropTable(
                name: "building");

            migrationBuilder.DropTable(
                name: "attribute");

            migrationBuilder.DropIndex(
                name: "IX_room_BuildingId",
                table: "room");

            migrationBuilder.DropColumn(
                name: "BuildingId",
                table: "room");

            migrationBuilder.AddColumn<string>(
                name: "Building",
                table: "room",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }
    }
}
