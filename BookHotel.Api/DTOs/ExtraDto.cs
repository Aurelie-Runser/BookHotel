using BookHotelApi.Models;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.DTOs
{
    public class ExtraDto
    {
        public int ExtraId { get; set; }
        public string ExtraName { get; set; } = string.Empty;
        public string ExtraDescription { get; set; } = string.Empty;
    }

    public class ExtraCreateDto
    {
        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 caractères.")]
        public string ExtraName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 caractères.")]
        public string ExtraDescription { get; set; } = string.Empty;
    }

    public class ExtraUpdateDto
    {
        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 caractères.")]
        public string ExtraName { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est requise.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 caractères.")]
        public string ExtraDescription { get; set; } = string.Empty;
    }

    public static class ExtraMapper
    {
        public static ExtraDto ToExtraDto(Extra extra)
        {
            return new ExtraDto
            {
                ExtraId = extra.ExtraId,
                ExtraName = extra.ExtraName,
                ExtraDescription = extra.ExtraDescription
            };
        }

        public static Extra ToExtraEntity(ExtraCreateDto dto)
        {
            return new Extra
            {
                ExtraName = dto.ExtraName,
                ExtraDescription = dto.ExtraDescription
            };
        }

        public static void UpdateExtraEntity(Extra extra, ExtraUpdateDto dto)
        {
            extra.ExtraName = dto.ExtraName;
            extra.ExtraDescription = dto.ExtraDescription;
        }
    }
}

