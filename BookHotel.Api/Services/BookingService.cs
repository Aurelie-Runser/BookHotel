using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;

namespace BookHotelApi.Services
{
    public class BookingService
    {
        private readonly BookingRepo _bookingRepo;

        public BookingService(BookingRepo bookingRepo)
        {
            _bookingRepo = bookingRepo;
        }

        public List<BookingDto>? GetBookings()
        {
            var bookings = _bookingRepo.GetBookings();
            if (bookings == null) return null;

            return bookings.Select(BookingMapper.ToBookingDto).ToList();
        }

        public BookingDto? GetBookingById(int bookingId)
        {
            var booking = _bookingRepo.GetBookingById(bookingId);
            if (booking == null) return null;

            return BookingMapper.ToBookingDto(booking);
        }

        public int AddBooking(BookingCreateDto bookingAdd, int userId)
        {

            try
            {
                var booking = BookingMapper.ToBookingEntity(bookingAdd, userId);

                return _bookingRepo.AddBooking(booking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de la réservation.", ex);
            }
        }

        public void UpdateBooking(BookingUpdateDto bookingUpdate, int userId)
        {
            var booking = _bookingRepo.GetBookingById(bookingUpdate.BookingId);
            if (booking == null)
                throw new KeyNotFoundException("La réservation n'existe pas.");

            BookingMapper.ToBookingEntity(bookingUpdate, userId);

            try
            {
                _bookingRepo.UpdateBooking(booking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la réservation.", ex);
            }
        }

        public void DeleteBooking(int bookingId, int userId)
        {
            var booking = _bookingRepo.GetBookingById(bookingId);
            if (booking == null)
                throw new KeyNotFoundException("La réservation n'existe pas.");

            if (userId != booking.BookingUserId)
                throw new UnauthorizedAccessException("Vous ne pouvez supprimer seulement les réservations que vous avez faites.");
            
            // if (booking.BookingStartDate >= DateTime.UtcNow)
            //     throw new InvalidOperationException("Vous ne pouvez supprimer pas supprimer une réservation qui a déjà commencé.");
            
            try
            {
                _bookingRepo.DeleteBooking(booking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la réservation.", ex);
            }
        }

    }
}
