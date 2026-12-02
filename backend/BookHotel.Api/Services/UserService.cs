using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using BookHotelApi.DTOs;
using Microsoft.IdentityModel.Tokens;
using BookHotelApi.Utils;

namespace BookHotelApi.Services
{
    public class UserService
    {
        private readonly ILogger<UserService> _logger;
        private readonly IUserRepo _userRepo;
        private readonly IRoleRepo _roleRepo;

        public UserService(ILogger<UserService> logger, IUserRepo userRepo, IRoleRepo roleRepo)
        {
            _logger = logger;
            _userRepo = userRepo;
            _roleRepo = roleRepo;
        }

        public UserDto? GetUserById(int UserId)
        {
            _logger.LogInformation("BH: Recherche utilisateur par ID {UserId}", UserId);

            var user = _userRepo.GetUserById(UserId);
            if (user == null)
            {
                _logger.LogWarning("BH: Aucun utilisateur trouvé avec ID {UserId}", UserId);
                return null;
            }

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
                _logger.LogInformation("BH: Tentative de création utilisateur {Email}", userAdd.UserEmail);

                var userExistingWithSameEmail = GetUserByEmail(userAdd.UserEmail);

                if (userExistingWithSameEmail != null)
                {
                    _logger.LogWarning("BH: Email déjà utilisé lors inscription {Email}", userAdd.UserEmail);

                    throw new InvalidOperationException(
                        "Un compte avec cet email existe déjà. Connectez-vous ou utilisez une autre adresse."
                    );
                }

                var user = UserMapper.ToUserEntity(userAdd);
                user.UserRoleId = _roleRepo.GetRoleIdByName(Roles.Utilisateur);

                var userCreated = _userRepo.AddUser(user);

                _logger.LogInformation("BH: Utilisateur créé avec succès {Email}", userAdd.UserEmail);

                var userCreatedWithRole = _userRepo.GetUserById(userCreated.UserId);

                return userCreatedWithRole!;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur création utilisateur {Email}", userAdd.UserEmail);

                throw new InvalidOperationException(
                    "Une erreur a été rencontrée lors de la création de votre compte.",
                    ex
                );
            }
        }

        public void UpdateUser(int userId, UserUpdateDto userUpdate)
        {
            try
            {
                _logger.LogInformation("BH: Tentative mise à jour utilisateur {UserId}", userId);

                var user = _userRepo.GetUserById(userId);

                if (user == null)
                {
                    _logger.LogWarning("BH: Utilisateur introuvable pour mise à jour {UserId}", userId);
                    throw new KeyNotFoundException("Votre compte est introuvable.");
                }

                user.UserFirstname = userUpdate.UserFirstname;
                user.UserLastname = userUpdate.UserLastname;
                user.UserEmail = userUpdate.UserEmail;

                if (!string.IsNullOrWhiteSpace(userUpdate.UserPassword))
                {
                    user.UserPassword = BCrypt.Net.BCrypt.HashPassword(userUpdate.UserPassword);
                    _logger.LogInformation("BH: Mot de passe modifié pour user {UserId}", userId);
                }

                _userRepo.UpdateUser();

                _logger.LogInformation("BH: Utilisateur mis à jour avec succès {UserId}", userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur mise à jour utilisateur {UserId}", userId);

                throw new InvalidOperationException(
                    "Une erreur a été rencontrée lors de la modification de votre compte.",
                    ex
                );
            }
        }

        public void DeleteUser(int userId)
        {
            try
            {
                _logger.LogInformation("BH: Tentative suppression utilisateur {UserId}", userId);

                var user = _userRepo.GetUserById(userId);

                if (user == null)
                {
                    _logger.LogWarning("BH: Utilisateur introuvable pour suppression {UserId}", userId);
                    throw new KeyNotFoundException("Votre compte est introuvable.");
                }

                _userRepo.DeleteUser(user);

                _logger.LogInformation("BH: Utilisateur supprimé avec succès {UserId}", userId);
            }
            catch (Exception ex) when (ex is not KeyNotFoundException)
            {
                _logger.LogError(ex, "BH: Erreur suppression utilisateur {UserId}", userId);

                throw new InvalidOperationException(
                    "Une erreur a été rencontrée lors de la suppression de votre compte.",
                    ex
                );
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
                _logger.LogInformation("BH: Tentative mise à jour des rôles utilisateurs par admin {UserId}", connectedUserId);

                if (users.Any(u => u.UserId == connectedUserId))
                {
                    _logger.LogWarning("BH: Tentative modification de son propre rôle {UserId}", connectedUserId);
                    throw new InvalidOperationException("Impossible de modifier son propre rôle.");
                }

                foreach (var user in users)
                {
                    var oldUser = _userRepo.GetUserById(user.UserId);

                    if (oldUser == null)
                    {
                        _logger.LogWarning("BH: Utilisateur introuvable lors de la mise à jour de rôle {UserId}", user.UserId);
                        throw new KeyNotFoundException($"Aucun utilisateur trouvé avec l'ID {user.UserId}.");
                    }

                    if (!object.Equals(oldUser.Role!.RoleName, user.UserRoleName))
                    {
                        oldUser.UserRoleId = _roleRepo.GetRoleIdByName(user.UserRoleName);

                        _logger.LogInformation(
                            "BH: Changement rôle user {UserId} vers rôle {Role}",
                            user.UserId,
                            oldUser.UserRoleId
                        );

                        continue;
                    }
                }

                _userRepo.UpdateUser();

                _logger.LogInformation("BH: Mise à jour rôles terminée");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: Erreur mise à jour des rôles utilisateurs");

                throw new InvalidOperationException(
                    "Erreur lors de la modification des rôles. Aucun changement appliqué.",
                    ex
                );
            }
        }
    }
}