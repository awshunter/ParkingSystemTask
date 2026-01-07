using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingSystem.DAL.Migrations
{
    public partial class MakePlateNumberNullable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ✅ ONLY: PlateNumber -> nullable
            migrationBuilder.AlterColumn<string>(
                name: "PlateNumber",
                table: "Fines",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ✅ revert back to not null
            migrationBuilder.AlterColumn<string>(
                name: "PlateNumber",
                table: "Fines",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);
        }
    }
}
