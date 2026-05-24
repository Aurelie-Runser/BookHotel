using System.ComponentModel.DataAnnotations;
using BookHotelApi.Data;
using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;

namespace BookHotelApi.Repository
{
    public class RoleRepo : IRoleRepo
    {
        private readonly BookHotelApiContext _context;

        public RoleRepo(BookHotelApiContext context)
        {
            _context = context;
        }

        public List<string> GetRoles()
        {
            return _context.Roles
                .Select(r => r.RoleName)
                .ToList();
        }

        public int GetRoleIdByName(string roleName)
        {
            var role = _context.Roles.FirstOrDefault(r => r.RoleName == roleName);
            if (role == null)
                throw new KeyNotFoundException($"Le rôle '{roleName}' n'existe pas.");

            return role.RoleId;
        }
    }
}