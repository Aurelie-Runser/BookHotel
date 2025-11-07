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
        public required DateTime BookingStartDate { get; set; }

        [Required(ErrorMessage = "Une date et heure de fin est obligatoire.")]
        public required DateTime BookingEndDate { get; set; }

        [Required(ErrorMessage = "Un utilisateur enregistré doit effectuer la réservation.")]
        public int BookingUserId { get; set; }

        [Required(ErrorMessage = "Une salle doit être réservé.")]
        public int BookingRoomId { get; set; }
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

        public static Booking ToBookingEntity(BookingCreateDto dto)
        {
            return new Booking
            {
                BookingStartDate = dto.BookingStartDate,
                BookingEndDate = dto.BookingEndDate,
                BookingUserId = dto.BookingUserId,
                BookingRoomId = dto.BookingRoomId
            };
        }

        // public static void UpdateRoomEntity(Room room, RoomUpdateDto dto)
        // {
        //     room.RoomName = dto.RoomName;
        //     room.RoomDescription = dto.RoomDescription;
        //     room.RoomPicture = dto.RoomPicture;
        //     room.RoomPrice = dto.RoomPrice;
        //     room.RoomCapacity = dto.RoomCapacity;
        //     room.RoomStar = dto.RoomStar;
        //     room.RoomIsOpen = dto.RoomIsOpen;
        // }
    }
}

