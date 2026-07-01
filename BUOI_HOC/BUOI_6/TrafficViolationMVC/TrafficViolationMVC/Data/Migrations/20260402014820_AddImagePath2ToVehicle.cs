using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrafficViolationMVC.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddImagePath2ToVehicle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath2",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath2",
                table: "Vehicles");
        }
    }
}
