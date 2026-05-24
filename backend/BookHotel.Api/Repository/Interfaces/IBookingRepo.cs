using BookHotelApi.Models;

namespace BookHotelApi.Repository.Interface
{
    public interface IBookingRepo
    {
        List<Booking>? GetBookings();

        List<Booking>? GetBookingsByUserId(int userId);

        Booking? GetBookingById(int bookingId);

        int AddBooking(Booking bookingAdd);

        void UpdateBooking(Booking booking);

        void DeleteBooking(Booking booking);

        bool IsRoomBooked(int roomId, DateOnly startDate, DateOnly endDate, int? bookingId = null);

        Booking? GetBookingByStripeSessionId(string sessionId);

        List<DateOnly> DatesBookedByRoom(int roomId);
    }
}