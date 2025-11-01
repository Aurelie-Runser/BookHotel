using Microsoft.AspNetCore.Mvc;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/user")]
    public class UserController : ControllerBase
    {
        // private readonly IConfiguration _configuration;

        public UserController(IConfiguration configuration)
        {
            // _configuration = configuration;
        }

        [HttpGet()]
        public IActionResult GetUserById()
        {
            var sentence = "Get User By Id";
            return Ok(sentence);
        }

        [HttpGet("login")]
        public IActionResult GetUserLogin()
        {
            var sentence = "Get User Login";
            return Ok(sentence);
        }

        [HttpPost]
        public IActionResult AddUser()
        {
            var sentence = "Add User";
            return Ok(sentence);
        }

        [HttpPut]
        public IActionResult UpdateUser()
        {
            var sentence = "Update User";
            return Ok(sentence);
        }

        [HttpDelete("user_id")]
        public IActionResult DeleteUser(int user_id)
        {
            var sentence = $"Delete User : {user_id}";
            return Ok(sentence);
        }
    }
}