using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookHotel.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddStripeFieldsToBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BookingPaymentStatus",
                table: "Booking",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BookingStripeSessionId",
                table: "Booking",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "BookingTotalPrice",
                table: "Booking",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BookingPaymentStatus",
                table: "Booking");

            migrationBuilder.DropColumn(
                name: "BookingStripeSessionId",
                table: "Booking");

            migrationBuilder.DropColumn(
                name: "BookingTotalPrice",
                table: "Booking");
        }
    }
}
