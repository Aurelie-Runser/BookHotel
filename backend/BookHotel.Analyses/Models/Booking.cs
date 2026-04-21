using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelAnalyses.Models
{
    [Table("Booking")]
    public class Booking
    {
        [Key]
        [Column("BookingId")]
        public int BookingId { get; set; }

        [Column("BookingStartDate")]
        public DateOnly BookingStartDate { get; set; }

        [Column("BookingEndDate")]
        public DateOnly BookingEndDate { get; set; }

        [Column("BookingRoomId")]
        public int BookingRoomId { get; set; }

        [ForeignKey(nameof(BookingRoomId))]
        public virtual Room? BookingRoom { get; set; }

        public virtual ICollection<Associate> Associates { get; set; } = new List<Associate>();
    }
}
