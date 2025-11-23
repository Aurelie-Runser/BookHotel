using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Services;
using System.Security.Claims;
using BookHotelApi.Utils;
using Microsoft.AspNetCore.RateLimiting;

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

        [Authorize]
        [HttpGet("profil")]
        public ActionResult<UserDto> GetProfile()
        {
            var userId = User.GetUserIdFromToken();
            
            var user = _userService.GetUserById(userId);

            if(user == null)
                return NotFound();

            return Ok(UserMapper.ToUserDto(user));
        }

        [HttpPost("login")]
        [EnableRateLimiting("authLimiter")]
        public IActionResult GetUserLogin([FromBody] UserLoginDto loginDto)
        {
            var user = _userService.GetUserByEmail(loginDto.Email);
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.UserPassword))
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });

            var token = _jwtService.GenerateToken(user);
            return Ok(new { token, role = user.Role!.RoleName });
        }

        [HttpPost]
        [EnableRateLimiting("authLimiter")]
        public IActionResult AddUser([FromBody] UserCreateDto userAdd)
        {
            var userExistingWithSameEmail = _userService.GetUserByEmail(userAdd.UserEmail);

            if (userExistingWithSameEmail != null)
                return Conflict( new { message = "Un utilisateur avec le même email existe déjà. Connectez-vous ou essayez avec une autre adresse mail." });

            _userService.AddUser(userAdd);

            var user = _userService.GetUserByEmail(userAdd.UserEmail);
            
            var token = _jwtService.GenerateToken(user!);

            return Created($"/user/{user!.UserId}", new { token, role = user.Role!.RoleName });
        }

        [Authorize]
        [HttpPut]
        public IActionResult UpdateUser([FromBody] UserUpdateDto userUpdate)
        {
            var userId = User.GetUserIdFromToken();

            _userService.UpdateUser(userId, userUpdate);
            return NoContent();
        }

        [Authorize]
        [HttpDelete]
        public IActionResult DeleteUser()
        {
            var userId = User.GetUserIdFromToken();

            _userService.DeleteUser(userId);
            return NoContent();
        }
    }
}