using BookHotelApi.Data;
using BookHotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Repository
{
    public class BookingRepo
    {
        private readonly BookHotelApiContext _context;

        public BookingRepo(BookHotelApiContext context)
        {
            _context = context;
        }

        public List<Booking>? GetBookings()
        {
            return _context.Bookings
                .Include(b => b.BookingUser)
                .Include(b => b.BookingRoom)
                .ToList();
        }

        public List<Booking>? GetBookingsByUserId(int userId)
        {
            return _context.Bookings
                .Include(b => b.BookingUser)
                .Include(b => b.BookingRoom)
                .Where(b => b.BookingUserId == userId)
                .ToList();
        }

        public Booking? GetBookingById(int bookingId)
        {
            var booking = _context.Bookings
                .Include(b => b.BookingUser)
                .Include(b => b.BookingRoom)
                .FirstOrDefault(b => b.BookingId == bookingId);

            return booking;
        }

        public bool IsExists(int bookingId)
        {
            return _context.Bookings.Any(r => r.BookingId == bookingId);
        }

        public bool IsRoomBooked(int roomId, DateTime startDate, DateTime endDate)
        {
            return _context.Bookings.Any(b =>
                b.BookingRoomId == roomId &&
                b.BookingStartDate < endDate &&
                b.BookingEndDate > startDate
            );
        }

        public int AddBooking(Booking bookingAdd)
        {
            try
            {
                _context.Bookings.Add(bookingAdd);
                _context.SaveChanges();
                return bookingAdd.BookingId;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de la réservation.", ex);
            }
        }

        public void UpdateBooking(Booking booking)
        {
            try
            {
                _context.Bookings.Update(booking);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la réservation.", ex);
            }
        }

        public void DeleteBooking(Booking booking)
        {
            try
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la réservation.", ex);
            }
        }
    }
}
