using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingSystem.DAL.Migrations
{
    /// <inheritdoc />
    public partial class BookingReserveWithoutPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FineIssued",
                table: "Bookings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FineIssued",
                table: "Bookings");
        }
    }
}
