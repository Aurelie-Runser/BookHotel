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
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 20 charactères.")]
        public string UserLastname { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Le prénom doit contenir entre 2 et 20 charactères.")]
        public string UserFirstname { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "L'email n'est pas au bon format")]
        public string UserEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Le mot de passe doit contenir entre 3 et 20 caractères.")]
        public string UserPassword { get; set; } = string.Empty;

        [Required]
        public int UserRoleId { get; set; }
    }
}
