using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelAnalyses.Models
{
    [Table("Room")]
    public class Room
    {
        [Key]
        [Column("RoomId")]
        public int RoomId { get; set; }

        [Column("RoomName")]
        public string RoomName { get; set; } = string.Empty;

        [Column("RoomPrice")]
        public decimal RoomPrice { get; set; }

        [InverseProperty("BookingRoom")]
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
