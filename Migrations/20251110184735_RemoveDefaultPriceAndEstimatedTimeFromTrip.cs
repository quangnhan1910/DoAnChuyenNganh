using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QNTBus_Web.Migrations
{
    /// <inheritdoc />
    public partial class RemoveDefaultPriceAndEstimatedTimeFromTrip : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultPrice",
                table: "Trips");

            migrationBuilder.DropColumn(
                name: "EstimatedTime",
                table: "Trips");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DefaultPrice",
                table: "Trips",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EstimatedTime",
                table: "Trips",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }
    }
}
