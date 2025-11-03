using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelApi.Models
{
    [Table("Room")]
    public class Room
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RoomId { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 20 charactères.")]
        public string RoomName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 charactères.")]
        public string RoomDescription { get; set; } = string.Empty;

        public byte[]? RoomPicture { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être positif")]
        public decimal RoomPrice { get; set; }

        [Required]
        [Range(1, 20)]
        public int RoomCapacity { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Une chambre ne peut avoir une note qu'entre 1 et 5 compris.")]
        public int RoomStar { get; set; }

        [Required]
        public bool RoomIsOpen { get; set; } = true;
    }
}
