    using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelAnalyses.Models
{
    [Table("Associate")]
    public class Associate
    {
        [Key]
        public int AssociateId { get; set; }
        
        [ForeignKey(nameof(Booking))]
        public int AssociateBookingId { get; set; }
        public virtual Booking? Booking { get; set; }

        [ForeignKey(nameof(Extra))]
        public int? AssociateExtraId { get; set; }
        public virtual Extra? Extra { get; set; }
    }
}
