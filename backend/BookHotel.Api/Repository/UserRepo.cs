using System.ComponentModel.DataAnnotations;
using BookHotelApi.Data;
using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace BookHotelApi.Repository
{
    public class UserRepo : IUserRepo
    {
        private readonly BookHotelApiContext _context;

        public UserRepo(BookHotelApiContext context)
        {
            _context = context;
        }

        public List<User>? GetUsers()
        {
            return _context.Users
                .Include(u => u.Role)
                .OrderBy(u => u.UserId)
                .ToList();
        }

        public User? GetUserById(int userId)
        {
            var user = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.UserId == userId);

            return user;
        }

        public User? GetUserByEmail(string userEmail)
        {
            var user = _context.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.UserEmail == userEmail);

            return user;
        }

        public User AddUser(User userAdd)
        {
            try
            {
                _context.Users.Add(userAdd);
                _context.SaveChanges();
                
                return userAdd;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de votre compte.", ex);
            }
        }

        public void UpdateUser()
        {
            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la modification de votre compte.", ex);
            }
        }

        public void DeleteUser(User user)
        {
            try
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de votre compte.", ex);
            }
        }
    }
}