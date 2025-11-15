using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QNTBus_Web.Migrations
{
    /// <inheritdoc />
    public partial class AddImagePathsToBus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePaths",
                table: "Buses",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePaths",
                table: "Buses");
        }
    }
}
