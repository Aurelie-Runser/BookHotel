using BookHotelApi.Models;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.DTOs
{
        public class BookingDto
    {
        public int BookingId { get; set; }
        public DateTime BookingStartDate { get; set; }
        public DateTime BookingEndDate { get; set; }
        public string? BookingUserName { get; set; } = string.Empty;
        public string? BookingRoomName { get; set; } = string.Empty;
        public List<ExtraDto>? BookingExtras { get; set; }
    }

    public class BookingDtoForList
    {
        public int BookingId { get; set; }
        public DateTime BookingStartDate { get; set; }
        public DateTime BookingEndDate { get; set; }
        public string? BookingUserName { get; set; } = string.Empty;
        public string? BookingRoomName { get; set; } = string.Empty;
        public int BookingExtrasNbr { get; set; } = 0;
    }

    public class BookingCreateDto
    {
        [Required(ErrorMessage = "Une date et heure de début est obligatoire.")]
        [DataType(DataType.DateTime)]
        public required DateTime BookingStartDate { get; set; }

        [Required(ErrorMessage = "Une date et heure de fin est obligatoire.")]
        [DataType(DataType.DateTime)]
        public required DateTime BookingEndDate { get; set; }

        [Required(ErrorMessage = "Une salle doit être réservée.")]
        [Range(1, int.MaxValue, ErrorMessage = "Salle invalide.")]
        public int BookingRoomId { get; set; }

        public List<int>? ExtrasId { get; set; }

        public void Validate()
        {
            if (BookingStartDate >= BookingEndDate)
                throw new ValidationException(
                    "La date de début doit être avant la date de fin.");

            if (BookingStartDate < DateTime.UtcNow)
                throw new ValidationException(
                    "La date de début ne peut pas être dans le passé."
                );
        }
    }

    public class BookingUpdateDto : BookingCreateDto
    {
        public int BookingId { get; set; }
    }

    public static class BookingMapper
    {
        public static List<BookingDtoForList> ToBookingDtoList(List<Booking> bookings)
        {
            if (bookings == null || bookings.Count == 0)
                return new List<BookingDtoForList>();

            return bookings
                .Select(booking => new BookingDtoForList
                {
                    BookingId = booking.BookingId,
                BookingStartDate = booking.BookingStartDate,
                BookingEndDate = booking.BookingEndDate,
                BookingUserName = booking.BookingUser != null 
                    ? (booking.BookingUser.UserFirstname ?? "") + " " + (booking.BookingUser.UserLastname ?? "")
                    : "Utilisateur inconnu",
                BookingRoomName = booking.BookingRoom?.RoomName,
                BookingExtrasNbr = booking.Associates.Count()
                })
                .ToList();
        }
        public static BookingDto ToBookingDto(Booking booking)
        {
            return new BookingDto
            {
                BookingId = booking.BookingId,
                BookingStartDate = booking.BookingStartDate,
                BookingEndDate = booking.BookingEndDate,
                BookingUserName = booking.BookingUser != null 
                    ? (booking.BookingUser.UserFirstname ?? "") + " " + (booking.BookingUser.UserLastname ?? "")
                    : "Utilisateur inconnu",
                BookingRoomName = booking.BookingRoom?.RoomName,
                BookingExtras = booking.Associates.Any()
                    ? booking.Associates
                        .Select(a => new ExtraDto
                        {
                            ExtraId = a.Extra!.ExtraId,
                            ExtraName = a.Extra.ExtraName,
                            ExtraDescription = a.Extra.ExtraDescription
                        })
                        .ToList()
                    : null
            };
        }

        public static Booking ToBookingCreateDtoToEntity(BookingCreateDto dto, int userId)
        {
            dto.Validate();

            return new Booking
            {
                BookingStartDate = dto.BookingStartDate,
                BookingEndDate = dto.BookingEndDate,
                BookingUserId = userId,
                BookingRoomId = dto.BookingRoomId
            };
        }

        public static void ToBookingUpdateDtoToEntity(Booking oldBooking, BookingUpdateDto newBooking)
        {
            newBooking.Validate();
            
            oldBooking.BookingStartDate = newBooking.BookingStartDate;
            oldBooking.BookingEndDate = newBooking.BookingEndDate;
            oldBooking.BookingRoomId = newBooking.BookingRoomId;
        }
    }
}

