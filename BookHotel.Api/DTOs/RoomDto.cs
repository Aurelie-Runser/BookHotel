using BookHotelApi.Models;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.DTOs
{
    public class RoomDto
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string RoomDescription { get; set; } = string.Empty;
        public byte[]? RoomPicture { get; set; }
        public decimal RoomPrice { get; set; }
        public int RoomCapacity { get; set; }
        public int RoomStar { get; set; }
        public bool RoomIsOpen { get; set; }
    }

    public class RoomReceiveDto
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string RoomDescription { get; set; } = string.Empty;
        public decimal RoomPrice { get; set; }
        public int RoomCapacity { get; set; }
        public int RoomStar { get; set; }
        public bool RoomIsOpen { get; set; }
    }

    public class RoomCreateDto
    {
        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 20 caractères.")]
        public string RoomName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 caractères.")]
        public string RoomDescription { get; set; } = string.Empty;

        public byte[]? RoomPicture { get; set; }

        [Required(ErrorMessage = "Le prix est requis.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être positif")]
        public decimal RoomPrice { get; set; }

        [Required(ErrorMessage = "La capacité est requise.")]
        [Range(1, 20, ErrorMessage = "La capacité doit être entre 1 et 20")]
        public int RoomCapacity { get; set; }

        [Required(ErrorMessage = "Le nombre d'étoiles est requis.")]
        [Range(1, 5, ErrorMessage = "Une chambre ne peut avoir une note qu'entre 1 et 5 compris.")]
        public int RoomStar { get; set; }

        public bool RoomIsOpen { get; set; } = true;
    }

    public class RoomUpdateDto
    {
        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 20 caractères.")]
        public string RoomName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 caractères.")]
        public string RoomDescription { get; set; } = string.Empty;

        public byte[]? RoomPicture { get; set; }

        [Required(ErrorMessage = "Le prix est requis.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être positif")]
        public decimal RoomPrice { get; set; }

        [Required(ErrorMessage = "La capacité est requise.")]
        [Range(1, 20, ErrorMessage = "La capacité doit être entre 1 et 20")]
        public int RoomCapacity { get; set; }

        [Required(ErrorMessage = "Le nombre d'étoiles est requis.")]
        [Range(1, 5, ErrorMessage = "Une chambre ne peut avoir une note qu'entre 1 et 5 compris.")]
        public int RoomStar { get; set; }

        [Required(ErrorMessage = "Le statut d'ouverture est requis.")]
        public bool RoomIsOpen { get; set; }
    }

    public static class RoomMapper
    {
        public static RoomDto ToRoomDto(Room room)
        {
            return new RoomDto
            {
                RoomId = room.RoomId,
                RoomName = room.RoomName,
                RoomDescription = room.RoomDescription,
                RoomPicture = room.RoomPicture,
                RoomPrice = room.RoomPrice,
                RoomCapacity = room.RoomCapacity,
                RoomStar = room.RoomStar,
                RoomIsOpen = room.RoomIsOpen
            };
        }

        public static RoomReceiveDto ToRoomReceiveDto(Room room)
        {
            return new RoomReceiveDto
            {
                RoomId = room.RoomId,
                RoomName = room.RoomName,
                RoomDescription = room.RoomDescription,
                RoomPrice = room.RoomPrice,
                RoomCapacity = room.RoomCapacity,
                RoomStar = room.RoomStar,
                RoomIsOpen = room.RoomIsOpen
            };
        }

        public static Room ToRoomEntity(RoomCreateDto dto)
        {
            return new Room
            {
                RoomName = dto.RoomName,
                RoomDescription = dto.RoomDescription,
                RoomPicture = dto.RoomPicture,
                RoomPrice = dto.RoomPrice,
                RoomCapacity = dto.RoomCapacity,
                RoomStar = dto.RoomStar,
                RoomIsOpen = dto.RoomIsOpen
            };
        }

        public static void UpdateRoomEntity(Room room, RoomUpdateDto dto)
        {
            room.RoomName = dto.RoomName;
            room.RoomDescription = dto.RoomDescription;
            room.RoomPicture = dto.RoomPicture;
            room.RoomPrice = dto.RoomPrice;
            room.RoomCapacity = dto.RoomCapacity;
            room.RoomStar = dto.RoomStar;
            room.RoomIsOpen = dto.RoomIsOpen;
        }
    }
}

