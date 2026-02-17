using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;
using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;
using BookHotelApi.Data;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Services
{
    public class BookingService
    {
        private readonly BookHotelApiContext _context;
        private readonly BookingRepo _bookingRepo;
        private readonly RoomRepo _roomRepo;
        private readonly AssociateService _associateService;

        public BookingService(BookHotelApiContext context, BookingRepo bookingRepo, RoomRepo roomRepo, AssociateService associateService)
        {
            _context = context;
            _bookingRepo = bookingRepo;
            _roomRepo = roomRepo;
            _associateService = associateService;
        }

        public List<BookingDtoForList>? GetBookings()
        {
            var bookings = _bookingRepo.GetBookings();
            if (bookings == null) return null;

            return BookingMapper.ToBookingDtoList(bookings);
        }

        public List<BookingDtoForList>? GetBookingsByUserId(int userId)
        {
            var bookings = _bookingRepo.GetBookingsByUserId(userId);
            if (bookings == null) return null;

            return BookingMapper.ToBookingDtoList(bookings);
        }

        public BookingDto? GetBookingById(int bookingId)
        {
            var booking = _bookingRepo.GetBookingById(bookingId);
            if (booking == null) return null;

            return BookingMapper.ToBookingDto(booking);
        }

        public int AddBooking(BookingCreateDto bookingAdd, int userId)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {

                try
                {
                    var room = _roomRepo.GetAvailableRoomById(bookingAdd.BookingRoomId);
                    if (room == null)
                        throw new KeyNotFoundException("Cette chambre n'existe pas ou est fermée.");

                    if (_bookingRepo.IsRoomBooked(bookingAdd.BookingRoomId, bookingAdd.BookingStartDate, bookingAdd.BookingEndDate))
                        throw new ValidationException("Cette chambre est déjà réservée pour ces dates.");
                    
                    var booking = BookingMapper.ToBookingCreateDtoToEntity(bookingAdd, userId);

                    var bookingCreatedId = _bookingRepo.AddBooking(booking);

                    if(!bookingAdd.ExtrasId.IsNullOrEmpty())
                        _associateService.AddAssociates(bookingAdd.ExtrasId!, bookingCreatedId);
                    
                    transaction.Commit();   
                    return bookingCreatedId;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de la réservation.", ex);
                }

            }
        }

        public void UpdateBooking(BookingUpdateDto bookingUpdate, int userId)
        {
            using (var transaction = _context.Database.BeginTransaction())
            {

                try
                {
                    var oldBooking = _bookingRepo.GetBookingById(bookingUpdate.BookingId);
                    
                    if (oldBooking == null)
                        throw new KeyNotFoundException("Cette réservation n'existe pas.");

                    if(oldBooking.BookingUserId != userId)
                        throw new UnauthorizedAccessException("Vous ne pouvez modifier que vos propres réservations.");

                    if (oldBooking.BookingStartDate <= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)))
                        throw new InvalidOperationException("Vous ne pouvez plus éditer cette réservation. Une réservation est éditable jusqu'à J-2.");
                                        
                    _associateService.UpdateAssociates(bookingUpdate.ExtrasId, bookingUpdate.BookingId);

                    transaction.Commit();
                    _bookingRepo.UpdateBooking(oldBooking);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la réservation.", ex);
                }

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
                    throw new UnauthorizedAccessException("Vous ne pouvez supprimer que vos propres réservations.");
                
                    if (booking.BookingStartDate <= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)))
                        throw new InvalidOperationException("Vous ne pouvez plus éditer cette réservation. Une réservation est éditable jusqu'à J-2.");
                
                _bookingRepo.DeleteBooking(booking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la réservation.", ex);
            }
        }

        public List<DateOnly>? DatesBookedByRoom(int roomId)
        {
            try
            {
                var roomExiste = _roomRepo.GetAvailableRoomById(roomId);
                if (roomExiste == null)
                    throw new KeyNotFoundException("La chambre n'existe pas.");
                
                var datesBookedByRoom = _bookingRepo.DatesBookedByRoom(roomId);
                
                return datesBookedByRoom.IsNullOrEmpty() ? null : datesBookedByRoom;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la récupération des dates réservées de la chambre.", ex);
            }
        }



    }
}
