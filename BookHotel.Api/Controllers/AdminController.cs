using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Services;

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
            var data = new
            {
                users = _userService.GetUsersAdmin(),
                roles = _roleService.GetRoles()
            };

            return Ok(data);
        }

        [HttpPut("users")]
        public IActionResult UpdateUsersAdmin()
        {
            var sentence = "Update All User";
            return Ok(sentence);
        }
    }
}