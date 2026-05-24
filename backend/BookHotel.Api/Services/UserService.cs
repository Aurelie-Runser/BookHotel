using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using BookHotelApi.DTOs;
using Microsoft.IdentityModel.Tokens;
using BookHotelApi.Utils;

namespace BookHotelApi.Services
{
    public class UserService
    {
        private readonly IUserRepo _userRepo;
        private readonly IRoleRepo _roleRepo;

        public UserService(IUserRepo userRepo, IRoleRepo roleRepo)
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
                    throw new InvalidOperationException("Un compte avec cet email existe déjà. Connectez-vous ou utilisez une autre adresse.");

                var user = UserMapper.ToUserEntity(userAdd);
                user.UserRoleId = _roleRepo.GetRoleIdByName(Roles.Utilisateur);

                var userCreated = _userRepo.AddUser(user);

                var userCreatedWithRole = _userRepo.GetUserById(userCreated.UserId);
                return userCreatedWithRole!;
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
                    throw new KeyNotFoundException("Votre compte est introuvable.");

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
                throw new KeyNotFoundException("Votre compte est introuvable.");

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

            var usersWithoutActuel = users
                .Where(u => u.UserId != userId)
                .Select(UserMapper.ToUserAdminDto)
                .ToList();

            return usersWithoutActuel.Any() ? usersWithoutActuel : null;
        }

        public void UpdateUsersAdmin(UserAdminDto[] users, int connectedUserId)
        {
            try
            {
                if (users.Any(u => u.UserId == connectedUserId))
                {
                    throw new InvalidOperationException("Impossible de modifier son propre rôle.");
                }

                foreach (var user in users)
                {
                    var oldUser = _userRepo.GetUserById(user.UserId);

                    if (oldUser == null)
                        throw new KeyNotFoundException($"Aucun utilisateur trouvé avec l'ID {user.UserId}.");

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
                throw new InvalidOperationException("Erreur lors de la modification des rôles. Aucun changement appliqué.", ex);
            }
        }
    }
}