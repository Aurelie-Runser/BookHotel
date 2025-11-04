using System.ComponentModel.DataAnnotations;
using BookHotelApi.Data;
using BookHotelApi.Models;

namespace BookHotelApi.Repository
{
    public class RoleRepo
    {
        private readonly BookHotelApiContext _context;

        public RoleRepo(BookHotelApiContext context)
        {
            _context = context;
        }

        public List<Role> GetRoles()
        {
            return _context.Roles.ToList();
        }
    }
}