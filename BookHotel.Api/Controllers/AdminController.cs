using Microsoft.AspNetCore.Mvc;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/admin")]
    public class AdminController : ControllerBase
    {
        // private readonly IConfiguration _configuration;

        public AdminController(IConfiguration configuration)
        {
            // _configuration = configuration;
        }

        [HttpGet("users")]
        public IActionResult GetUser()
        {
            var sentence = "Get All User";
            return Ok(sentence);
        }

        [HttpPut("users")]
        public IActionResult UpdateUsers()
        {
            var sentence = "Update All User";
            return Ok(sentence);
        }
    }
}