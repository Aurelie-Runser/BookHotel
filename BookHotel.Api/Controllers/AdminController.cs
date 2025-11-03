using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Services;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/admin")]
    public class AdminController : ControllerBase
    {
        private readonly RoleService _roleService;

        public AdminController(RoleService roleService)
        {
            _roleService = roleService;
        }

        [HttpGet("users")]
        public IActionResult GetUsers()
        {
            var data = new
            {
                user = "Get All User",
                roles = _roleService.GetRoles()
            };

            return Ok(data);
        }

        [HttpPut("users")]
        public IActionResult UpdateUsers()
        {
            var sentence = "Update All User";
            return Ok(sentence);
        }
    }
}