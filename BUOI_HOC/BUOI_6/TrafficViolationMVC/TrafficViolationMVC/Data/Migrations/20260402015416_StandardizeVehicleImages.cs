using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrafficViolationMVC.Data.Migrations
{
    /// <inheritdoc />
    public partial class StandardizeVehicleImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath2",
                table: "Vehicles");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "VehicleImages",
                newName: "ImagePath");

            migrationBuilder.AddColumn<bool>(
                name: "IsMain",
                table: "VehicleImages",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMain",
                table: "VehicleImages");

            migrationBuilder.RenameColumn(
                name: "ImagePath",
                table: "VehicleImages",
                newName: "ImageUrl");

            migrationBuilder.AddColumn<string>(
                name: "ImagePath2",
                table: "Vehicles",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
