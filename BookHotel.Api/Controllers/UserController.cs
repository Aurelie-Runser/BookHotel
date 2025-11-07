using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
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

        // [Authorize]
        [HttpGet("profil")]
        public ActionResult<UserDto> GetProfile()
        {
            // var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub);
            // if (userIdClaim == null)
            //     return Unauthorized(new { message = "Token invalide." });

            // if (!int.TryParse(userIdClaim.Value, out int userId))
            //     return BadRequest(new { message = "ID utilisateur invalide dans le token." });

            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });
            // -----------------------------

            var user = _userService.GetUserById(userId);
            if (user == null)
                return NotFound(new { message = "Utilisateur introuvable." });

            return Ok(user);
        }

        [HttpPost("login")]
        public IActionResult GetUserLogin([FromBody] UserLoginDto loginDto)
        {
            var user = _userService.GetUserByEmail(loginDto.Email);
            
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.UserPassword))
                return Unauthorized(new { message = "Email ou mot de passe incorrect" });

            // var token = _jwtService.GenerateToken(user);
            return Ok(new { token = user.UserId });
        }

        [HttpPost]
        public IActionResult AddUser([FromBody] UserCreateDto userAdd)
        {
            var userExistingWithSameEmail = _userService.GetUserByEmail(userAdd.UserEmail);

            if (userExistingWithSameEmail != null)
                return Conflict( new { message = "Un utilisateur avec le même email existe déjà. Connectez-vous ou essayez avec une autre adresse mail." });

            var userId = _userService.AddUser(userAdd);

            return Created($"/user/{userId}", new { token = userId });
        }

        [HttpPut]
        public IActionResult UpdateUser([FromBody] UserUpdateDto userUpdate)
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });

            // --------------------------------

            _userService.UpdateUser(userId, userUpdate);
            return NoContent();
        }

        [HttpDelete]
        public IActionResult DeleteUser()
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });

            // --------------------------------

            _userService.DeleteUser(userId);
            return NoContent();
        }
    }
}