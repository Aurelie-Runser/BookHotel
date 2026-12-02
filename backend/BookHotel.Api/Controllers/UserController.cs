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
        private readonly ILogger<UserController> _logger;
        private readonly JwtService _jwtService;
        private readonly UserService _userService;

        public UserController(ILogger<UserController > logger, JwtService jwtService, UserService userService)
        {
            _logger = logger;
            _jwtService = jwtService;
            _userService = userService;
        }

        [Authorize]
        [HttpGet("profil")]
        public ActionResult<UserDto> GetProfil()
        {
            var userId = User.GetUserIdFromToken();
            
            var user = _userService.GetUserById(userId);

            if(user == null)
                return NotFound();

            return Ok(user);
        }

        [HttpPost("login")]
        [EnableRateLimiting("authLimiter")]
        public IActionResult GetUserLogin([FromBody] UserLoginDto loginDto)
        {
            _logger.LogInformation("BH: Tentative de connexion à l'utilisateur {Email}", loginDto.Email);

            var user = _userService.GetUserByEmail(loginDto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.UserPassword))
            { 
                _logger.LogWarning("BH: Échec de connexion pour l'utilisateur {Email}", loginDto.Email);        
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });
            }

            var token = _jwtService.GenerateToken(user);

            _logger.LogInformation("BH: Connexion réussie pour l'utilisateur {Email}", loginDto.Email);
            return Ok(new { token, role = user.Role!.RoleName });
        }

        [HttpPost]
        [EnableRateLimiting("authLimiter")]
        public IActionResult AddUser([FromBody] UserCreateDto userAdd)
        {
           var user = _userService.AddUser(userAdd);
            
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