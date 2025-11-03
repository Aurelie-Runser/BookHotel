using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Services;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/user")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;

        public UserController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{UserId}")]
        public ActionResult<UserDto> GetUserById(int UserId)
        {
            var user = _userService.GetUserById(UserId);

            if (user == null)
                return NotFound();
            
            return Ok(user);
        }

        // [HttpGet("login")]
        // public IActionResult GetUserLogin()
        // {
        //     var sentence = "Get User Login";
        //     return Ok(sentence);
        // }

        [HttpPost]
        public IActionResult AddUser([FromBody] UserCreateDto userAdd)
        {
            var user = UserMapper.ToUserEntity(userAdd);
            _userService.AddUser(user);

            var sentence = $"Add User. Id : {user.UserId}";
            return Ok(sentence);
        }

        // [HttpPut]
        // public IActionResult UpdateUser()
        // {
        //     var sentence = "Update User";
        //     return Ok(sentence);
        // }

        // [HttpDelete("user_id")]
        // public IActionResult DeleteUser(int user_id)
        // {
        //     var sentence = $"Delete User : {user_id}";
        //     return Ok(sentence);
        // }
    }
}