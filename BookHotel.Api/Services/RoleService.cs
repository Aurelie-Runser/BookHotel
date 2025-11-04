using System.ComponentModel.DataAnnotations;
using BookHotelApi.Models;
using BookHotelApi.Repository;

namespace BookHotelApi.Services
{
    public class RoleService
    {
        private readonly RoleRepo _roleRepo;

        public RoleService(RoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public List<Role> GetRoles()
        {
            return _roleRepo.GetRoles();
        }
    }
}