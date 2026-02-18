using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BookHotelApi.Utils;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Models
{
    [Table("Users")]
    [Index(nameof(UserEmail), IsUnique = true)]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("UserId")]
        public int UserId { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 2)]
        [Column("UserLastname")]
        public string UserLastname { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 2)]
        [Column("UserFirstname")]
        public string UserFirstname { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Column("UserEmail")]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        [Column("UserPassword")]
        public string UserPassword { get; set; } = string.Empty;

        [Required]
        [Column("UserRoleId")]
        public int UserRoleId { get; set; } = 1;

        [ForeignKey("UserRoleId")]
        public Role? Role { get; set; }

        [InverseProperty("BookingUser")]
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
