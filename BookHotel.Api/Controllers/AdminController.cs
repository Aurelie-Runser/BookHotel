using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Services;
using BookHotelApi.DTOs;

namespace BookHotelApi.Controllers
{
    [ApiController]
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
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });
            // --------------------------------

            var user = _userService.GetUserById(userId);
            if (user == null)
                return NotFound(new { message = "Votre compte n'a pas été trouvé. La liste des utilisateurs vous a été refusé." });

            var data = new
            {
                users = _userService.GetUsersAdmin(userId),
                roles = _roleService.GetRoles()
            };

            return Ok(data);
        }

        [HttpPut("users")]
        public IActionResult UpdateUsersAdmin([FromBody] UserAdminDto[] users)
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });
            // --------------------------------

            _userService.UpdateUsersAdmin(users);

            return NoContent();
        }
    }
}