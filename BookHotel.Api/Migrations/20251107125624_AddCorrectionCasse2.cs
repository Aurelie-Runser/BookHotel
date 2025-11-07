using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookHotel.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddCorrectionCasse2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "]?",
                table: "Room",
                newName: "RoomPicture");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RoomPicture",
                table: "Room",
                newName: "]?");
        }
    }
}
