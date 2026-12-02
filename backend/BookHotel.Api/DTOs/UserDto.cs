using BookHotelApi.Models;
using BookHotelApi.Utils;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace BookHotelApi.DTOs
{
    public class UserDto
    {
        public string UserLastname { get; set; } = string.Empty;
        public string UserFirstname { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
    }

    public class UserLoginDto
    {
        [Required(ErrorMessage = "L'email est requis.")]
        [EmailAddress(ErrorMessage = "L'email n'est pas au bon format.")]
        [StringLength(254, MinimumLength = 6, ErrorMessage = "L'email doit contenir entre 6 et 254 caractères.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est requis.")]
        public string Password { get; set; } = string.Empty;
    }

    public class UserReceiveDto
    {
        [Required(ErrorMessage = "Le nom est requis.")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 20 caractères.")]
        [RegularExpression("^[A-Za-zÀ-ÖØ-öø-ÿ' -]+$", 
            ErrorMessage = "Le nom de famille ne peut contenir que des lettres, des espaces, des tirets et des apostrophes.")]
        public string UserLastname { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est requis.")]
        [StringLength(20, MinimumLength = 2, ErrorMessage = "Le prénom doit contenir entre 2 et 20 caractères.")]
        [RegularExpression("^[A-Za-zÀ-ÖØ-öø-ÿ' -]+$", 
            ErrorMessage = "Le prénom ne peut contenir que des lettres, des espaces, des tirets et des apostrophes.")]
        public string UserFirstname { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est requis.")]
        [EmailAddress(ErrorMessage = "L'email n'est pas au bon format.")]
        [StringLength(254, MinimumLength = 6, ErrorMessage = "L'email doit contenir entre 6 et 254 caractères.")]
        public string UserEmail { get; set; } = string.Empty;
    }

    public class UserCreateDto : UserReceiveDto
    {
        [Required(ErrorMessage = "Le mot de passe est requis.")]
        [StringLength(254, MinimumLength = 12, ErrorMessage = "Le mot de passe doit contenir entre 12 et 254 caractères.")]
        [RegularExpression(
            @"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$",
            ErrorMessage = "Le mot de passe doit contenir au moins une lettre, un chiffre et un caractère spécial."
        )]
        public string UserPassword { get; set; } = string.Empty;
    }

    public class UserUpdateDto : UserReceiveDto
    {
        [StringLength(254, MinimumLength = 12, ErrorMessage = "Le mot de passe doit contenir entre 12 et 254 caractères.")]
        [RegularExpression(
            @"^(?=.*[a-zA-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$",
            ErrorMessage = "Le mot de passe doit contenir au moins une lettre, un chiffre et un caractère spécial."
        )]
        public string? UserPassword { get; set; }
    }

        public class UserAdminDto
    {
        public int UserId { get; set; }
        public required string UserRoleName { get; set; }
    }

    public class UserAdminDtoExtand : UserAdminDto
    {
        public string UserLastname { get; set; } = string.Empty;
        public string UserFirstname { get; set; } = string.Empty;
    }

    public class AdminUsersResponseDto
    {
        public List<UserAdminDtoExtand>? Users { get; set; }
        public List<string>? Roles { get; set; }
    }

    public static class UserMapper
    {
        public static UserDto ToUserDto(User user)
        {
            return new UserDto
            {
                UserLastname = user.UserLastname,
                UserFirstname = user.UserFirstname,
                UserEmail = user.UserEmail
            };
        }

        public static UserAdminDtoExtand ToUserAdminDto(User user)
        {
            return new UserAdminDtoExtand
            {
                UserId = user.UserId,
                UserLastname = user.UserLastname,
                UserFirstname = user.UserFirstname,
                UserRoleName = user.Role!.RoleName
            };
        }

        public static User ToUserEntity(UserCreateDto dto)
        {
            return new User
            {
                UserLastname = dto.UserLastname,
                UserFirstname = dto.UserFirstname,
                UserEmail = dto.UserEmail,
                UserPassword = BCrypt.Net.BCrypt.HashPassword(dto.UserPassword),
            };
        }
    }
}