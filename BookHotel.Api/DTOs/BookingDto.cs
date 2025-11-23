using BookHotelApi.Models;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.DTOs
{
    public class BookingDto
    {
        public int BookingId { get; set; }
        public DateTime BookingStartDate { get; set; }
        public DateTime BookingEndDate { get; set; }
        public int BookingUserId { get; set; }
        public string? BookingUserName { get; set; } = string.Empty;
        public int BookingRoomId { get; set; }
        public string? BookingRoomName { get; set; } = string.Empty;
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

        // public int[] ExtrasId { get; set; } = [];

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (BookingStartDate >= BookingEndDate)
                yield return new ValidationResult(
                    "La date de début doit être avant la date de fin.",
                    new[] { nameof(BookingStartDate), nameof(BookingEndDate) }
                );

            if (BookingStartDate < DateTime.UtcNow)
                yield return new ValidationResult(
                    "La date de début ne peut pas être dans le passé.",
                    new[] { nameof(BookingStartDate) }
                );
        }
    }

    public class BookingUpdateDto : BookingCreateDto
    {
        public int BookingId { get; set; }
    }

    public static class BookingMapper
    {
        public static BookingDto ToBookingDto(Booking booking)
        {
            return new BookingDto
            {
                BookingId = booking.BookingId,
                BookingStartDate = booking.BookingStartDate,
                BookingEndDate = booking.BookingEndDate,
                BookingUserId = booking.BookingUserId,
                BookingUserName = booking.BookingUser != null 
                    ? (booking.BookingUser.UserFirstname ?? "") + " " + (booking.BookingUser.UserLastname ?? "")
                    : "Utilisateur inconnu",
                BookingRoomId = booking.BookingRoomId,
                BookingRoomName = booking.BookingRoom?.RoomName,
            };
        }

        public static Booking ToBookingEntity(BookingCreateDto dto, int userId)
        {
            return new Booking
            {
                BookingStartDate = dto.BookingStartDate,
                BookingEndDate = dto.BookingEndDate,
                BookingUserId = userId,
                BookingRoomId = dto.BookingRoomId
            };
        }
    }
}

