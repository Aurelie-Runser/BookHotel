using BookHotelApi.Data;
using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Repository
{
    public class BookingRepo : IBookingRepo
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
                .Include(b => b.Associates)
                .ToList();
        }

        public List<Booking>? GetBookingsByUserId(int userId)
        {
            return _context.Bookings
                .Include(b => b.BookingUser)
                .Include(b => b.BookingRoom)
                .Include(b => b.Associates)
                .Where(b => b.BookingUserId == userId)
                .ToList();
        }

        public Booking? GetBookingById(int bookingId)
        {
            var booking = _context.Bookings
                .Include(b => b.BookingUser)
                .Include(b => b.BookingRoom)
                .Include(b => b.Associates)
                    .ThenInclude(a => a.Extra)
                .FirstOrDefault(b => b.BookingId == bookingId);

            return booking;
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
        
        public bool IsRoomBooked(int roomId, DateOnly startDate, DateOnly endDate, int? bookingId = null)
        {
            return _context.Bookings.Any(b =>
                b.BookingRoomId == roomId &&
                b.BookingStartDate < endDate &&
                b.BookingEndDate > startDate &&
                (!bookingId.HasValue || b.BookingId != bookingId.Value)
            );
        }

        public Booking? GetBookingByStripeSessionId(string sessionId)
        {
            return _context.Bookings
                .Include(b => b.BookingUser)
                .Include(b => b.BookingRoom)
                .Include(b => b.Associates)
                    .ThenInclude(a => a.Extra)
                .FirstOrDefault(b => b.BookingStripeSessionId == sessionId);
        }

        public List<DateOnly> DatesBookedByRoom(int roomId)
        {
            DateOnly startDate = DateOnly.FromDateTime(DateTime.UtcNow.Date);
            DateOnly endDate = startDate.AddMonths(2);

            // Récupérer les périodes réservées qui chevauchent la période recherchée
            var periodesBookedByRoom = _context.Bookings
                .Where(b => b.BookingRoomId == roomId &&
                            b.BookingEndDate >= startDate &&
                            b.BookingStartDate <= endDate)
                .Select(b => new
                {
                    b.BookingStartDate,
                    b.BookingEndDate
                })
                .ToList();

            // Générer toutes les dates possibles
            var allDates = new List<DateOnly>();

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                allDates.Add(date);
            }

            // Garder les dates réservées
            var availableDates = allDates
                .Where(date => periodesBookedByRoom
                    .Any(p => date >= p.BookingStartDate && date <= p.BookingEndDate))
                .ToList();

            return availableDates;
        }

    }
}
