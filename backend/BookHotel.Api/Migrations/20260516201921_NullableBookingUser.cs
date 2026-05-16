using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookHotel.Api.Migrations
{
    /// <inheritdoc />
    public partial class NullableBookingUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Users_BookingUserId",
                table: "Booking");

            migrationBuilder.AlterColumn<int>(
                name: "BookingUserId",
                table: "Booking",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Users_BookingUserId",
                table: "Booking",
                column: "BookingUserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Users_BookingUserId",
                table: "Booking");

            migrationBuilder.AlterColumn<int>(
                name: "BookingUserId",
                table: "Booking",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Users_BookingUserId",
                table: "Booking",
                column: "BookingUserId",
                principalTable: "Users",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
