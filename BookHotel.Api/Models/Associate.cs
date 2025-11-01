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
        public int AssociateExtraId { get; set; }
        
        [Required]
        public int AssociateBookingId { get; set; }
    }
}
