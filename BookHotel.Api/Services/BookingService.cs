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

        public int AddBooking(BookingCreateDto bookingAdd)
        {
            // var bookings = _bookingRepo.GetBookings()?.Find(r => r.BookingName == bookingAdd.BookingName);

            // if (bookings != null)
            //     throw new InvalidOperationException("Une réservation avec le même nom existe déjà.");


            try
            {
                var booking = BookingMapper.ToBookingEntity(bookingAdd);

                Console.Write("COUCOU");
                
                return _bookingRepo.AddBooking(booking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de la réservation.", ex);
            }
        }

        // public void UpdateBooking(int bookingId, BookingUpdateDto bookingUpdate)
        // {
        //     var booking = _bookingRepo.GetBookingById(bookingId);
        //     if (booking == null)
        //         throw new InvalidOperationException("La réservation n'existe pas.");

        //     BookingMapper.UpdateBookingEntity(booking, bookingUpdate);

        //     try
        //     {
        //         _bookingRepo.UpdateBooking(booking);
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la réservation.", ex);
        //     }
        // }

        // public void DeleteBooking(int bookingId)
        // {
        //     var booking = _bookingRepo.GetBookingById(bookingId);
        //     if (booking == null)
        //         throw new InvalidOperationException("La réservation n'existe pas.");

        //     try
        //     {
        //         _bookingRepo.DeleteBooking(booking);
        //     }
        //     catch (Exception ex)
        //     {
        //         throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la réservation.", ex);
        //     }
        // }

    }
}
