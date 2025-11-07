using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookHotel.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Booking_BookingRoomId",
                table: "Booking",
                column: "BookingRoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Booking_BookingUserId",
                table: "Booking",
                column: "BookingUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Associate_AssociateBookingId",
                table: "Associate",
                column: "AssociateBookingId");

            migrationBuilder.CreateIndex(
                name: "IX_Associate_AssociateExtraId",
                table: "Associate",
                column: "AssociateExtraId");

            migrationBuilder.AddForeignKey(
                name: "FK_Associate_Booking_AssociateBookingId",
                table: "Associate",
                column: "AssociateBookingId",
                principalTable: "Booking",
                principalColumn: "BookingId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate",
                column: "AssociateExtraId",
                principalTable: "Extra",
                principalColumn: "ExtraId",
                onDelete: ReferentialAction.Cascade);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Associate_Booking_AssociateBookingId",
                table: "Associate");

            migrationBuilder.DropForeignKey(
                name: "FK_Associate_Extra_AssociateExtraId",
                table: "Associate");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Room_BookingRoomId",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_User_BookingUserId",
                table: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_Booking_BookingRoomId",
                table: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_Booking_BookingUserId",
                table: "Booking");

            migrationBuilder.DropIndex(
                name: "IX_Associate_AssociateBookingId",
                table: "Associate");

            migrationBuilder.DropIndex(
                name: "IX_Associate_AssociateExtraId",
                table: "Associate");
        }
    }
}
