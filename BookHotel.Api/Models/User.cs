using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookHotelApi.Models
{
    [Table("User")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int UserId { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 2)]
        public string UserLastname { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 2)]
        public string UserFirstname { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 3)]
        public string UserPassword { get; set; } = string.Empty;

        [Required]
        // Foreign Key
        public int UserRoleId { get; set; } = 1;
    }
}
