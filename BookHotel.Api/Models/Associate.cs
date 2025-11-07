    using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelApi.Models
{
    [Table("Associate")]
    public class Associate
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AssociateId { get; set; }

        [Required]
        [ForeignKey(nameof(Extra))]
        public int AssociateExtraId { get; set; }
        public virtual Extra? Extra { get; set; }
        
        [Required]
        [ForeignKey(nameof(Booking))]
        public int AssociateBookingId { get; set; }
        public virtual Booking? Booking { get; set; }
    }
}
