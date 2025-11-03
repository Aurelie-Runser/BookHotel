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
        private readonly JwtService _jwtService;
        private readonly UserService _userService;

        public UserController(JwtService jwtService, UserService userService)
        {
            _jwtService = jwtService;
            _userService = userService;
        }

        // [HttpGet("{UserId}")]
        // public ActionResult<UserDto> GetUserById(int UserId)
        // {
        //     var user = _userService.GetUserById(UserId);

        //     if (user == null)
        //         return NotFound();
            
        //     return Ok(user);
        // }

        [HttpPost("login")]
        public IActionResult GetUserLogin([FromBody] UserLoginDto loginDto)
        {
            var user = _userService.GetUserByEmail(loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.UserPassword))
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });

            var token = _jwtService.GenerateToken(user);
            return Ok(new { token });
        }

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