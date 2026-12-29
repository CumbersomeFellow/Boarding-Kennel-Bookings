using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardingKennelBookings.Migrations
{
    /// <inheritdoc />
    public partial class AddDogDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Age",
                table: "Dogs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Food",
                table: "Dogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MedicalNotes",
                table: "Dogs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "Dogs",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Age",
                table: "Dogs");

            migrationBuilder.DropColumn(
                name: "Food",
                table: "Dogs");

            migrationBuilder.DropColumn(
                name: "MedicalNotes",
                table: "Dogs");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "Dogs");
        }
    }
}
