using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelApi.Models
{
    [Table("Extra")]
    public class Extra
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ExtraId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 charactères.")]
        public string ExtraName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 charactères.")]
        public string ExtraDescription { get; set; } = string.Empty;

        public virtual ICollection<Associate> Associates { get; set; } = new List<Associate>();
    }
}
