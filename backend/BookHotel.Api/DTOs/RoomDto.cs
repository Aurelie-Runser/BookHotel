using BookHotelApi.Models;
using BookHotelApi.Utils;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.DTOs
{
    public class RoomDto
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string RoomDescription { get; set; } = string.Empty;
        public string? RoomPictureUrl { get; set; }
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
        public string? RoomPictureUrl { get; set; }
        public decimal RoomPrice { get; set; }
        public int RoomCapacity { get; set; }
        public int RoomStar { get; set; }
        public bool RoomIsOpen { get; set; }
    }

    public class RoomReceiveBaseDto
    {
        [ModelBinder(BinderType = typeof(CleanStringModelBinder))]
        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 caractères.")]
        [RegularExpression("^[A-Za-zÀ-ÖØ-öø-ÿ0-9' -]+$", 
            ErrorMessage = "Le nom de la chambre ne peut contenir que des lettres, des chiffres, des espaces, des tirets et des apostrophes.")]
        public string RoomName { get; set; } = string.Empty;

        [ModelBinder(BinderType = typeof(CleanStringModelBinder))]
        [Required(ErrorMessage = "La description est requise.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 caractères.")]
        [RegularExpression("^[^<>]+$", ErrorMessage = "Les caractères < et > ne sont pas autorisés.")]
        public string RoomDescription { get; set; } = string.Empty;

        [ImageValidator]
        public byte[]? RoomPicture { get; set; }

        [Required(ErrorMessage = "Le prix est requis.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être supérieur à 0.")]
        public decimal RoomPrice { get; set; }

        [Required(ErrorMessage = "La capacité est requise.")]
        [Range(1, 20, ErrorMessage = "La capacité doit être entre 1 et 20.")]
        public int RoomCapacity { get; set; }

        [Required(ErrorMessage = "Le nombre d'étoiles est requis.")]
        [Range(1, 5, ErrorMessage = "Le nombre d'étoiles doit être entre 1 et 5.")]
        public int RoomStar { get; set; }

        [Required(ErrorMessage = "Le statut d'ouverture est requis.")]
        public bool RoomIsOpen { get; set; } = true;
    }

    public class RoomCreateDto : RoomReceiveBaseDto
    {
    }

    public class RoomUpdateDto : RoomReceiveBaseDto
    {
        [Required(ErrorMessage = "L'identifiant de la chambre est requis.")]
        public int RoomId { get; set; }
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
                RoomPictureUrl = room.RoomPicture != null ? Convert.ToBase64String(room.RoomPicture) : null,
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
                RoomPictureUrl = room.RoomPicture != null ? Convert.ToBase64String(room.RoomPicture) : null,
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

