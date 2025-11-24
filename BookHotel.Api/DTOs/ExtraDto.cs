using BookHotelApi.Models;
using BookHotelApi.Utils;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.DTOs
{
    public class ExtraDto
    {
        public int ExtraId { get; set; }
        public string ExtraName { get; set; } = string.Empty;
        public string ExtraDescription { get; set; } = string.Empty;
    }

    public class ExtraReceiveDto
    {
        [ModelBinder(BinderType = typeof(CleanStringModelBinder))]
        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 caractères.")]
        [RegularExpression("^[A-Za-zÀ-ÖØ-öø-ÿ0-9' -]+$", 
            ErrorMessage = "Le nom de l'extra ne peut contenir que des lettres, des chiffres, des espaces, des tirets et des apostrophes.")]        public string ExtraName { get; set; } = string.Empty;

        [ModelBinder(BinderType = typeof(CleanStringModelBinder))]
        [Required(ErrorMessage = "La description est requise.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 caractères.")]
        [RegularExpression("^[^<>]+$", ErrorMessage = "Les caractères < et > ne sont pas autorisés.")]
        public string ExtraDescription { get; set; } = string.Empty;
    }

    public class ExtraBatchUpdateDto
    {
        [Required(ErrorMessage = "L'ID est requis.")]
        public int ExtraId { get; set; }

        [ModelBinder(BinderType = typeof(CleanStringModelBinder))]
        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Le nom doit contenir entre 3 et 50 caractères.")]
        [RegularExpression("^[A-Za-zÀ-ÖØ-öø-ÿ0-9' -]+$", 
            ErrorMessage = "Le nom de l'extra ne peut contenir que des lettres, des chiffres, des espaces, des tirets et des apostrophes.")]
        public string ExtraName { get; set; } = string.Empty;

        [ModelBinder(BinderType = typeof(CleanStringModelBinder))]
        [Required(ErrorMessage = "La description est requise.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "La description doit contenir entre 5 et 100 caractères.")]
        [RegularExpression("^[^<>]+$", ErrorMessage = "Les caractères < et > ne sont pas autorisés.")]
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

        public static Extra ToExtraEntity(ExtraReceiveDto dto)
        {
            return new Extra
            {
                ExtraName = dto.ExtraName,
                ExtraDescription = dto.ExtraDescription
            };
        }

        public static void UpdateExtraEntity(Extra extra, ExtraReceiveDto dto)
        {
            extra.ExtraName = dto.ExtraName;
            extra.ExtraDescription = dto.ExtraDescription;
        }
    }
}

