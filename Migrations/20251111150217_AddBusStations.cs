using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QNTBus_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddBusStations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ArrivalStationId",
                table: "Trips",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartureStationId",
                table: "Trips",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BusStations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusStations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Trips_ArrivalStationId",
                table: "Trips",
                column: "ArrivalStationId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_DepartureStationId",
                table: "Trips",
                column: "DepartureStationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_BusStations_ArrivalStationId",
                table: "Trips",
                column: "ArrivalStationId",
                principalTable: "BusStations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Trips_BusStations_DepartureStationId",
                table: "Trips",
                column: "DepartureStationId",
                principalTable: "BusStations",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Trips_BusStations_ArrivalStationId",
                table: "Trips");

            migrationBuilder.DropForeignKey(
                name: "FK_Trips_BusStations_DepartureStationId",
                table: "Trips");

            migrationBuilder.DropTable(
                name: "BusStations");

            migrationBuilder.DropIndex(
                name: "IX_Trips_ArrivalStationId",
                table: "Trips");

            migrationBuilder.DropIndex(
                name: "IX_Trips_DepartureStationId",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "ArrivalStationId",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "DepartureStationId",
                table: "Trips");
        }
    }
}
