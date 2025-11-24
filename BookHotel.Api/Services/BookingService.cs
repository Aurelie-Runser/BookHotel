using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.Services
{
    public class BookingService
    {
        private readonly BookingRepo _bookingRepo;
        private readonly RoomRepo _roomRepo;

        public BookingService(BookingRepo bookingRepo, RoomRepo roomRepo)
        {
            _bookingRepo = bookingRepo;
            _roomRepo = roomRepo;
        }

        public List<BookingDto>? GetBookings()
        {
            var bookings = _bookingRepo.GetBookings();
            if (bookings == null) return null;

            return bookings.Select(BookingMapper.ToBookingDto).ToList();
        }

        public List<BookingDto>? GetBookingsByUserId(int userId)
        {
            var bookings = _bookingRepo.GetBookingsByUserId(userId);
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
                var room = _roomRepo.GetAvailableRoomById(bookingAdd.BookingRoomId);
                if (room == null)
                    throw new KeyNotFoundException("La chambre que vous voulez réserver n'existe pas ou est fermée.");

                if (_bookingRepo.IsRoomBooked(bookingAdd.BookingRoomId, bookingAdd.BookingStartDate, bookingAdd.BookingEndDate))
                    throw new ValidationException("La chambre est déjà réservée à ce créneau.");
                
                var booking = BookingMapper.ToBookingCreateDtoToEntity(bookingAdd, userId);

                return _bookingRepo.AddBooking(booking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de la réservation.", ex);
            }
        }

        public void UpdateBooking(BookingUpdateDto bookingUpdate, int userId)
        {
            try
            {
                var oldBooking = _bookingRepo.GetBookingById(bookingUpdate.BookingId);
                
                if (oldBooking == null)
                    throw new KeyNotFoundException("La réservation que vous voulez modifier n'existe pas.");

                if(oldBooking.BookingUserId != userId)
                    throw new UnauthorizedAccessException("Vous pouvez modifier seulement les réservations que vous avez faites.");

                if (oldBooking.BookingStartDate <= DateTime.UtcNow)
                    throw new InvalidOperationException("Vous ne pouvez pas modifier une réservation qui a déjà commencé.");

                var room = _roomRepo.GetAvailableRoomById(bookingUpdate.BookingRoomId);
                if (room == null)
                    throw new KeyNotFoundException("La chambre que vous voulez réserver n'existe pas ou est fermée.");

                if (_bookingRepo.IsRoomBooked(bookingUpdate.BookingRoomId, bookingUpdate.BookingStartDate, bookingUpdate.BookingEndDate, bookingUpdate.BookingId))
                    throw new ValidationException("La chambre est déjà réservée à ce créneau.");
                
                BookingMapper.ToBookingUpdateDtoToEntity(oldBooking, bookingUpdate);

                _bookingRepo.UpdateBooking(oldBooking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la réservation.", ex);
            }
        }

        public void DeleteBooking(int bookingId, int userId)
        {
            try
            {
                var booking = _bookingRepo.GetBookingById(bookingId);
                if (booking == null)
                    throw new KeyNotFoundException("La réservation n'existe pas.");

                if (userId != booking.BookingUserId)
                    throw new UnauthorizedAccessException("Vous pouvez supprimer seulement les réservations que vous avez faites.");
                
                if (booking.BookingEndDate <= DateTime.UtcNow)
                    throw new InvalidOperationException("Vous ne pouvez pas supprimer une réservation qui est déjà terminée.");
                
                _bookingRepo.DeleteBooking(booking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la réservation.", ex);
            }
        }

    }
}
