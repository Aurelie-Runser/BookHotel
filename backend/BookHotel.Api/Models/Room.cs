using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelApi.Models
{
    [Table("Room")]
    public class Room
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("RoomId")]
        public int RoomId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 charactères.")]
        [Column("RoomName")]
        public string RoomName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 charactères.")]
        [Column("RoomDescription")]
        public string RoomDescription { get; set; } = string.Empty;

        [Column("RoomPicture")]
        public byte[]? RoomPicture { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le prix doit être positif")]
        [Column("RoomPrice")]
        public decimal RoomPrice { get; set; }

        [Required]
        [Range(1, 20)]
        [Column("RoomCapacity")]
        public int RoomCapacity { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Une chambre ne peut avoir une note qu'entre 1 et 5 compris.")]
        [Column("RoomStar")]
        public int RoomStar { get; set; }

        [Required]
        [Column("RoomIsOpen")]
        public bool RoomIsOpen { get; set; } = true;

        [InverseProperty("BookingRoom")]
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
