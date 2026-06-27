using BookHotelApi.Data;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Repository;
using BookHotelApi.Services.Interface;
using System.ComponentModel.DataAnnotations;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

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
        private readonly ILogger<BookingService> _logger;

        public BookingService(BookHotelApiContext context, IBookingRepo bookingRepo, IRoomRepo roomRepo, IExtraRepo extraRepo, IAssociateService associateService, IStripeService stripeService, ILogger<BookingService> logger)
        {
            _context = context;
            _bookingRepo = bookingRepo;
            _roomRepo = roomRepo;
            _extraRepo = extraRepo;
            _associateService = associateService;
            _stripeService = stripeService;
            _logger = logger;
        }

        public List<BookingDtoForList>? GetBookings()
        {
            _logger.LogInformation("BH: Tentative récupération de l'ensemble des réservations");

            var bookings = _bookingRepo.GetBookings();
            if (bookings == null)
            {
                _logger.LogWarning("BH: Aucune réservation trouvée");
                return null;
            }

            var result = BookingMapper.ToBookingDtoList(bookings);
            _logger.LogInformation("BH: Récupération des réservations réussie avec succès ({Count})", result.Count);
            return result;
        }

        public List<BookingDtoForList>? GetBookingsByUserId(int userId)
        {
            _logger.LogInformation("BH: Tentative récupération des réservations pour l'utilisateur {UserId}", userId);

            var bookings = _bookingRepo.GetBookingsByUserId(userId);
            if (bookings == null)
            {
                _logger.LogWarning("BH: Aucune réservation trouvée pour l'utilisateur {UserId}", userId);
                return null;
            }

            var result = BookingMapper.ToBookingDtoList(bookings);
            _logger.LogInformation("BH: Récupération des réservations de l'utilisateur {UserId} réussie avec succès ({Count})", userId, result.Count);
            return result;
        }

        public BookingDto? GetBookingById(int bookingId, int userId)
        {
            _logger.LogInformation("BH: Tentative récupération de la réservation {BookingId} pour l'utilisateur {UserId}", bookingId, userId);

            var booking = _bookingRepo.GetBookingById(bookingId);
            
            if (booking == null)
            {
                _logger.LogWarning("BH: Réservation introuvable {BookingId}", bookingId);
                return null;
            }

            if (booking.BookingUserId != userId)
            {
                _logger.LogWarning("BH: Accès non autorisé à la réservation {BookingId} par l'utilisateur {UserId}", bookingId, userId);
                throw new UnauthorizedAccessException("Vous n'avez pas les droits pour consulter cette réservation.");
            }

            var result = BookingMapper.ToBookingDto(booking);
            _logger.LogInformation("BH: Récupération de la réservation {BookingId} réussie avec succès", bookingId);
            return result;
        }

        public object CreateBookingCheckout(BookingCreateDto bookingAdd, int userId)
        {
            _logger.LogInformation("BH: Tentative création de session checkout pour utilisateur {UserId} et chambre {RoomId}", userId, bookingAdd.BookingRoomId);

            try
            {
                bookingAdd.Validate();

                var room = _roomRepo.GetAvailableRoomById(bookingAdd.BookingRoomId);
                if (room == null)
                {
                    _logger.LogWarning("BH: Chambre introuvable ou fermée pour le checkout de réservation de l'utilisateur {UserId} et chambre {RoomId}", userId, bookingAdd.BookingRoomId);
                    throw new KeyNotFoundException("Cette chambre n'existe pas ou est fermée.");
                }

                if (_bookingRepo.IsRoomBooked(bookingAdd.BookingRoomId, bookingAdd.BookingStartDate, bookingAdd.BookingEndDate))
                {
                    _logger.LogWarning("BH: Chambre déjà réservée pour les dates demandées pour la chambre {RoomId}", bookingAdd.BookingRoomId);
                    throw new ValidationException("Cette chambre est déjà réservée pour ces dates.");
                }

                List<Extra>? extras = null;
                if (!bookingAdd.ExtrasId.IsNullOrEmpty())
                {
                    extras = bookingAdd.ExtrasId!
                        .Select(id =>
                        {
                            var extra = _extraRepo.GetExtraById(id);
                            if (extra == null)
                            {
                                _logger.LogWarning("BH: Extra introuvable {ExtraId} pour le checkout de réservation de l'utilisateur {UserId}", id, userId);
                                throw new KeyNotFoundException($"L'extra avec l'ID {id} n'existe pas.");
                            }
                            return extra;
                        })
                        .ToList();
                }

                var session = _stripeService.CreateCheckoutSession(room, extras, bookingAdd.BookingStartDate, bookingAdd.BookingEndDate);

                _logger.LogInformation("BH: Session checkout créée avec succès {SessionId} pour utilisateur {UserId}", session.Id, userId);

                return new
                {
                    checkoutUrl = session.Url,
                    sessionId = session.Id
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la création de la session checkout pour utilisateur {UserId}", userId);
                throw;
            }
        }

        public BookingDto ConfirmBookingPayment(string sessionId, int userId)
        {
            _logger.LogInformation("BH: Tentative confirmation paiement réservation session {SessionId} pour utilisateur {UserId}", sessionId, userId);

            var stripeSession = _stripeService.GetSession(sessionId);

            if (stripeSession.PaymentStatus != "paid")
            {
                _logger.LogWarning("BH: Paiement non finalisé pour session {SessionId}", sessionId);
                throw new InvalidOperationException("Le paiement n'a pas été effectué.");
            }

            var existingBooking = _bookingRepo.GetBookingByStripeSessionId(sessionId);
            if (existingBooking != null)
            {
                _logger.LogInformation("BH: Réservation déjà confirmée pour session {SessionId}", sessionId);
                return BookingMapper.ToBookingDto(existingBooking);
            }

            var metadata = stripeSession.Metadata;
            if (metadata == null || !metadata.ContainsKey("roomId") || !metadata.ContainsKey("startDate") || !metadata.ContainsKey("endDate"))
            {
                _logger.LogWarning("BH: Données de session invalides pour session {SessionId}", sessionId);
                throw new InvalidOperationException("Données de session invalides.");
            }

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
                    {
                        _logger.LogWarning("BH: Chambre introuvable ou fermée pour session {SessionId}", sessionId);
                        throw new KeyNotFoundException("Cette chambre n'existe pas ou est fermée.");
                    }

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

                    _bookingRepo.UpdateBooking(booking);
                    transaction.Commit();

                    var createdBooking = _bookingRepo.GetBookingById(bookingCreatedId);
                    var result = BookingMapper.ToBookingDto(createdBooking!);

                    _logger.LogInformation("BH: Confirmation paiement réservation réussie avec succès pour session {SessionId}", sessionId);
                    return result;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError(ex, "BH: Erreur lors de la confirmation du paiement pour session {SessionId}", sessionId);
                    throw new InvalidOperationException("Une erreur a été rencontrée lors de la confirmation de la réservation.", ex);
                }
            }
        }

        public void UpdateBooking(BookingUpdateDto bookingUpdate, int userId)
        {
            _logger.LogInformation("BH: Tentative mise à jour réservation {BookingId} par utilisateur {UserId}", bookingUpdate.BookingId, userId);

            using (var transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    var oldBooking = _bookingRepo.GetBookingById(bookingUpdate.BookingId);
                    
                    if (oldBooking == null)
                    {
                        _logger.LogWarning("BH: Réservation introuvable {BookingId}", bookingUpdate.BookingId);
                        throw new KeyNotFoundException("Cette réservation n'existe pas.");
                    }

                    if(oldBooking.BookingUserId != userId)
                    {
                        _logger.LogWarning("BH: Accès non autorisé à la mise à jour de la réservation {BookingId} par l'utilisateur {UserId}", bookingUpdate.BookingId, userId);
                        throw new UnauthorizedAccessException("Vous ne pouvez modifier que vos propres réservations.");
                    }

                    if (oldBooking.BookingStartDate <= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)))
                    {
                        _logger.LogWarning("BH: Tentative modification trop tardive de la réservation {BookingId}", bookingUpdate.BookingId);
                        throw new InvalidOperationException("Vous ne pouvez plus éditer cette réservation. Une réservation est éditable jusqu'à J-2.");
                    }
                                        
                    _associateService.UpdateAssociates(bookingUpdate.ExtrasId, bookingUpdate.BookingId);
                    _bookingRepo.UpdateBooking(oldBooking);
                    transaction.Commit();

                    _logger.LogInformation("BH: Mise à jour réservation {BookingId} réussie avec succès", bookingUpdate.BookingId);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    _logger.LogError(ex, "BH: Erreur lors de la mise à jour de la réservation {BookingId}", bookingUpdate.BookingId);
                    throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la réservation.", ex);
                }
            }
        }

        public void DeleteBooking(int bookingId, int userId)
        {
            _logger.LogInformation("BH: Tentative suppression réservation {BookingId} par utilisateur {UserId}", bookingId, userId);

            try
            {
                var booking = _bookingRepo.GetBookingById(bookingId);
                if (booking == null)
                {
                    _logger.LogWarning("BH: Réservation introuvable {BookingId}", bookingId);
                    throw new KeyNotFoundException("La réservation n'existe pas.");
                }

                if (userId != booking.BookingUserId)
                {
                    _logger.LogWarning("BH: Accès non autorisé à la suppression de la réservation {BookingId} par l'utilisateur {UserId}", bookingId, userId);
                    throw new UnauthorizedAccessException("Vous ne pouvez supprimer que vos propres réservations.");
                }

                if (booking.BookingStartDate <= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(2)))
                {
                    _logger.LogWarning("BH: Tentative suppression trop tardive de la réservation {BookingId}", bookingId);
                    throw new InvalidOperationException("Vous ne pouvez plus éditer cette réservation. Une réservation est éditable jusqu'à J-2.");
                }

                _bookingRepo.DeleteBooking(booking);

                _logger.LogInformation("BH: Suppression réservation {BookingId} réussie avec succès", bookingId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la suppression de la réservation {BookingId}", bookingId);
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la réservation.", ex);
            }
        }

        public List<DateOnly>? DatesBookedByRoom(int roomId)
        {
            _logger.LogInformation("BH: Tentative récupération des dates réservées pour la chambre {RoomId}", roomId);

            try
            {
                var roomExiste = _roomRepo.GetAvailableRoomById(roomId);
                if (roomExiste == null)
                {
                    _logger.LogWarning("BH: Chambre introuvable {RoomId}", roomId);
                    throw new KeyNotFoundException("La chambre n'existe pas.");
                }

                var datesBookedByRoom = _bookingRepo.DatesBookedByRoom(roomId);
                if (datesBookedByRoom.IsNullOrEmpty())
                {
                    _logger.LogWarning("BH: Aucune date réservée trouvée pour la chambre {RoomId}", roomId);
                    return null;
                }

                _logger.LogInformation("BH: Récupération des dates réservées réussie avec succès pour la chambre {RoomId}", roomId);
                return datesBookedByRoom;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur lors de la récupération des dates réservées de la chambre {RoomId}", roomId);
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la récupération des dates réservées de la chambre.", ex);
            }
        }



    }
}
