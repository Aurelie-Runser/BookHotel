using BookHotelApi.Data;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Repository;
using BookHotelApi.Services.Interface;
using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Services
{
    public class BookingService
    {
        private readonly BookHotelApiContext _context;
        private readonly IBookingRepo _bookingRepo;
        private readonly IRoomRepo _roomRepo;
        private readonly IExtraRepo _extraRepo;
        private readonly IAssociateService _associateService;
        private readonly IStripeService _stripeService;

        public BookingService(BookHotelApiContext context, IBookingRepo bookingRepo, IRoomRepo roomRepo, IExtraRepo extraRepo, IAssociateService associateService, IStripeService stripeService)
        {
            _context = context;
            _bookingRepo = bookingRepo;
            _roomRepo = roomRepo;
            _extraRepo = extraRepo;
            _associateService = associateService;
            _stripeService = stripeService;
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

        public BookingDto? GetBookingById(int bookingId, int userId)
        {
            var booking = _bookingRepo.GetBookingById(bookingId);
            
            if (booking == null) return null;

            if (booking.BookingUserId != userId) 
                throw new UnauthorizedAccessException("Vous n'avez pas les droits pour consulter cette réservation.");

            return BookingMapper.ToBookingDto(booking);
        }

        public object CreateBookingCheckout(BookingCreateDto bookingAdd, int userId)
        {
            bookingAdd.Validate();

            var room = _roomRepo.GetAvailableRoomById(bookingAdd.BookingRoomId);
            if (room == null)
                throw new KeyNotFoundException("Cette chambre n'existe pas ou est fermée.");

            if (_bookingRepo.IsRoomBooked(bookingAdd.BookingRoomId, bookingAdd.BookingStartDate, bookingAdd.BookingEndDate))
                throw new ValidationException("Cette chambre est déjà réservée pour ces dates.");

            List<Extra>? extras = null;
            if (!bookingAdd.ExtrasId.IsNullOrEmpty())
            {
                extras = bookingAdd.ExtrasId!
                    .Select(id =>
                    {
                        var extra = _extraRepo.GetExtraById(id);
                        if (extra == null)
                            throw new KeyNotFoundException($"L'extra avec l'ID {id} n'existe pas.");
                        return extra;
                    })
                    .ToList();
            }

            var session = _stripeService.CreateCheckoutSession(room, extras, bookingAdd.BookingStartDate, bookingAdd.BookingEndDate);

            return new
            {
                checkoutUrl = session.Url,
                sessionId = session.Id
            };
        }

        public BookingDto ConfirmBookingPayment(string sessionId, int userId)
        {
            var stripeSession = _stripeService.GetSession(sessionId);

            if (stripeSession.PaymentStatus != "paid")
                throw new InvalidOperationException("Le paiement n'a pas été effectué.");

            var existingBooking = _bookingRepo.GetBookingByStripeSessionId(sessionId);
            if (existingBooking != null)
                return BookingMapper.ToBookingDto(existingBooking);

            var metadata = stripeSession.Metadata;
            if (metadata == null || !metadata.ContainsKey("roomId") || !metadata.ContainsKey("startDate") || !metadata.ContainsKey("endDate"))
                throw new InvalidOperationException("Données de session invalides.");

            var roomId = int.Parse(metadata["roomId"]);
            var startDate = DateOnly.Parse(metadata["startDate"]);
            var endDate = DateOnly.Parse(metadata["endDate"]);
            var extrasIdStr = metadata.ContainsKey("extrasId") ? metadata["extrasId"] : null;

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var room = _roomRepo.GetAvailableRoomById(roomId);
                    if (room == null)
                        throw new KeyNotFoundException("Cette chambre n'existe pas ou est fermée.");

                    List<Extra>? extras = null;
                    List<int>? extrasIds = null;
                    if (!string.IsNullOrEmpty(extrasIdStr))
                    {
                        extrasIds = extrasIdStr.Split(',').Select(int.Parse).ToList();
                        extras = extrasIds
                            .Select(id => _extraRepo.GetExtraById(id))
                            .Where(e => e != null)
                            .Cast<Extra>()
                            .ToList();
                    }

                    var totalPrice = _stripeService.CalculateTotal(room, extras, startDate, endDate);

                    var booking = new Booking
                    {
                        BookingStartDate = startDate,
                        BookingEndDate = endDate,
                        BookingUserId = userId,
                        BookingRoomId = roomId,
                        BookingStripeSessionId = sessionId,
                        BookingPaymentStatus = "paid",
                        BookingTotalPrice = totalPrice
                    };

                    var bookingCreatedId = _bookingRepo.AddBooking(booking);

                    if (extrasIds != null && extrasIds.Any())
                        _associateService.AddAssociates(extrasIds, bookingCreatedId);

                    transaction.Commit();

                    var createdBooking = _bookingRepo.GetBookingById(bookingCreatedId);
                    return BookingMapper.ToBookingDto(createdBooking!);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new InvalidOperationException("Une erreur a été rencontrée lors de la confirmation de la réservation.", ex);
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

                    if (booking.BookingStartDate <= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)))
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
