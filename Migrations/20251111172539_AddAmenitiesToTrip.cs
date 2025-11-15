using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QNTBus_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddAmenitiesToTrip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Amenities",
                table: "Trips",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amenities",
                table: "Trips");
        }
    }
}
