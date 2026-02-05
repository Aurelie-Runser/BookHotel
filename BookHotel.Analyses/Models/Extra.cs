using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelAnalyses.Models
{
    [Table("Extra")]
    public class Extra
    {
        [Key]
        public int ExtraId { get; set; }

        public string ExtraName { get; set; } = string.Empty;

        public string ExtraDescription { get; set; } = string.Empty;

        public double ExtraPrice { get; set; } = 0.01;

        public virtual ICollection<Associate> Associates { get; set; } = new List<Associate>();
    }
}
