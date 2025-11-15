using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QNTBus_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddSeatStatusToBusSeat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "BusSeats",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "BusSeats");
        }
    }
}
