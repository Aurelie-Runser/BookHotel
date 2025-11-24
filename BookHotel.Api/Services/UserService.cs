using System.ComponentModel.DataAnnotations;
using BookHotelApi.Models;
using BookHotelApi.Repository;
using BookHotelApi.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BookHotelApi.Services
{
    public class UserService
    {
        private readonly UserRepo _userRepo;
        private readonly RoleRepo _roleRepo;

        public UserService(UserRepo userRepo, RoleRepo roleRepo)
        {
            _userRepo = userRepo;
            _roleRepo = roleRepo;
        }

        public UserDto? GetUserById(int UserId)
        {
            var user = _userRepo.GetUserById(UserId);
            if (user == null) return null;

            return UserMapper.ToUserDto(user);
        }

        public User? GetUserRoleById(int UserId)
        {
            var user = _userRepo.GetUserById(UserId);
            if (user == null) return null;

            return user;
        }

        public User? GetUserByEmail(string UserEmail)
        {
            var user = _userRepo.GetUserByEmail(UserEmail);
            if (user == null) return null;

            return user;
        }

        public User AddUser(UserCreateDto userAdd)
        {

            try
            {
                var userExistingWithSameEmail = GetUserByEmail(userAdd.UserEmail);

                if (userExistingWithSameEmail != null)
                    throw new InvalidOperationException("Un utilisateur avec le même email existe déjà. Connectez-vous ou essayez avec une autre adresse mail.");

                var user = UserMapper.ToUserEntity(userAdd);
                
                user.UserPassword = BCrypt.Net.BCrypt.HashPassword(userAdd.UserPassword);
                _userRepo.AddUser(user);

                return user;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de votre compte.", ex);
            }
        }

        public void UpdateUser(int userId, UserUpdateDto userUpdate)
        {
            try
            {
                var user = _userRepo.GetUserById(userId);

                if (user == null)
                    throw new KeyNotFoundException("Votre compte n'a pas été trouvé. Rien n'a été modifié.");

                user.UserFirstname = userUpdate.UserFirstname;
                user.UserLastname = userUpdate.UserLastname;
                user.UserEmail = userUpdate.UserEmail;

                if (!string.IsNullOrWhiteSpace(userUpdate.UserPassword))
                {
                    user.UserPassword = BCrypt.Net.BCrypt.HashPassword(userUpdate.UserPassword);
                }

                _userRepo.UpdateUser();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la modification de votre compte.", ex);
            }
        }

        public void DeleteUser(int userId)
        {
            var user = _userRepo.GetUserById(userId);

            if (user == null)
                throw new KeyNotFoundException("Votre compte n'a pas été trouvé. Rien n'a été supprimé.");

            try
            {
                _userRepo.DeleteUser(user);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de votre compte.", ex);
            }
        }

        public List<UserAdminDtoExtand>? GetUsersAdmin(int userId)
        // public List<User>? GetUsersAdmin()
        {
            var users = _userRepo.GetUsers();
            if (users == null) return null;

            return users
                .Where(u => u.UserId != userId)
                .Select(UserMapper.ToUserAdminDto)
                .ToList();
            // return users.ToList();
        }

        public void UpdateUsersAdmin(UserAdminDto[] users, int connectedUserId)
        {
            try
            {
                if (users.Any(u => u.UserId == connectedUserId))
                {
                    throw new UnauthorizedAccessException("Vous ne pouvez pas modifier votre propre rôle.");
                }

                foreach (var user in users)
                {
                    var oldUser = _userRepo.GetUserById(user.UserId);

                    if (oldUser == null)
                        throw new KeyNotFoundException($"Aucun utilisateur avec l'ID {user.UserId} n'a été trouvé.");

                    if (!object.Equals(oldUser.Role!.RoleName, user.UserRoleName))
                    {
                        oldUser.UserRoleId = _roleRepo.GetRoleIdByName(user.UserRoleName);
                        continue;
                    }
                }

                _userRepo.UpdateUser();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la modification des rôles des utilisateurs. Aucun de vos changement n'a été pris en compte.", ex);
            }
        }

        public object? GetProfil()
        {
            throw new NotImplementedException();
        }
    }
}