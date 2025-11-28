using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelApi.Models
{
    [Table("Booking")]
    public class Booking
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("BookingId")]
        public int BookingId { get; set; }

        [Required]
        [Column("BookingStartDate")]
        public DateTime BookingStartDate { get; set; }

        [Required]
        [Column("BookingEndDate")]
        public DateTime BookingEndDate { get; set; }

        [Required]
        [Column("BookingUserId")]
        public int BookingUserId { get; set; }

        [ForeignKey(nameof(BookingUserId))]
        public virtual User? BookingUser { get; set; }

        [Required]
        [Column("BookingRoomId")]
        public int BookingRoomId { get; set; }

        [ForeignKey(nameof(BookingRoomId))]
        public virtual Room? BookingRoom { get; set; }

        public virtual ICollection<Associate> Associates { get; set; } = new List<Associate>();
    }
}
