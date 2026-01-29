using System;
using System.ComponentModel.DataAnnotations;

namespace BookHotelApi.Utils
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ImageValidatorAttribute : ValidationAttribute
    {
        private const int MaxSizeInBytes = 2 * 1024 * 1024; // 2 Mo

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var bytes = value as byte[];

            if (bytes == null || bytes.Length == 0)
            {
                return ValidationResult.Success; // autoriser null, use [Required] si nécessaire
            }

            // Vérifier la taille
            if (bytes.Length > MaxSizeInBytes)
            {
                return new ValidationResult("La photo est trop volumineuse (2 Mo maximum).");
            }

            // Vérifier le type via magic numbers
            if (!IsAllowedImageType(bytes))
            {
                return new ValidationResult("Format de fichier non autorisé (jpg, png, webp uniquement).");
            }

            return ValidationResult.Success;
        }

        private bool IsAllowedImageType(byte[] bytes)
        {
            if (bytes.Length < 12) return false;

            // JPEG : FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF) return true;

            // PNG : 89 50 4E 47 0D 0A 1A 0A
            if (bytes[0] == 0x89 && bytes[1] == 0x50 &&
                bytes[2] == 0x4E && bytes[3] == 0x47 &&
                bytes[4] == 0x0D && bytes[5] == 0x0A &&
                bytes[6] == 0x1A && bytes[7] == 0x0A) return true;

            // WebP : RIFF .... WEBP
            if (bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46 &&
                bytes[8] == 0x57 && bytes[9] == 0x45 && bytes[10] == 0x42 && bytes[11] == 0x50) return true;

            return false;
        }
    }
}
