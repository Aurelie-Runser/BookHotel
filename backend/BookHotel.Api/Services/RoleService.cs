using System.ComponentModel.DataAnnotations;
using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;

namespace BookHotelApi.Services
{
    public class RoleService
    {
        private readonly IRoleRepo _roleRepo;

        public RoleService(IRoleRepo roleRepo)
        {
            _roleRepo = roleRepo;
        }

        public List<string> GetRoles()
        {
            return _roleRepo.GetRoles();
        }
    }
}