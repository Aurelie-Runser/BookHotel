using System.ComponentModel.DataAnnotations;
using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using Microsoft.Extensions.Logging;

namespace BookHotelApi.Services
{
    public class RoleService
    {
        private readonly IRoleRepo _roleRepo;
        private readonly ILogger<RoleService> _logger;

        public RoleService(IRoleRepo roleRepo, ILogger<RoleService> logger)
        {
            _roleRepo = roleRepo;
            _logger = logger;
        }

        public List<string> GetRoles()
        {
            _logger.LogInformation("BH: Tentative récupération des rôles");

            var roles = _roleRepo.GetRoles();
            _logger.LogInformation("BH: Récupération des rôles réussie avec succès ({Count})", roles?.Count ?? 0);
            return roles;
        }
    }
}