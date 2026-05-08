using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Services;
using BookHotelApi.DTOs;
using BookHotelApi.Utils;
using Microsoft.AspNetCore.Authorization;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Authorize(Roles = Roles.Administrateur)]
    [Route("/admin")]
    public class AdminController : ControllerBase
    {
        private readonly RoleService _roleService;
        private readonly UserService _userService;

        public AdminController(RoleService roleService, UserService userService)
        {
            _roleService = roleService;
            _userService = userService;
        }

        [HttpGet("users")]
        public ActionResult GetUsersAdmin()
        {
            var userId = User.GetUserIdFromToken();
            
            var data = new AdminUsersResponseDto
            {
                Users = _userService.GetUsersAdmin(userId),
                Roles = _roleService.GetRoles()
            };

            return Ok(data);
        }

        [HttpPut("users")]
        public IActionResult UpdateUsersAdmin([FromBody] UserAdminDto[] users)
        {
            var userId = User.GetUserIdFromToken();

            _userService.UpdateUsersAdmin(users, userId);

            return NoContent();
        }
    }
}