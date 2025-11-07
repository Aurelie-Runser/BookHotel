using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookHotel.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddAssociation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Room_BookingRoomId",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_User_BookingUserId",
                table: "Booking");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Room_BookingRoomId",
                table: "Booking",
                column: "BookingRoomId",
                principalTable: "Room",
                principalColumn: "RoomId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_User_BookingUserId",
                table: "Booking",
                column: "BookingUserId",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Room_BookingRoomId",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_User_BookingUserId",
                table: "Booking");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Room_BookingRoomId",
                table: "Booking",
                column: "BookingRoomId",
                principalTable: "Room",
                principalColumn: "RoomId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_User_BookingUserId",
                table: "Booking",
                column: "BookingUserId",
                principalTable: "User",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
