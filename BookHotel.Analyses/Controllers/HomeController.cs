using Microsoft.AspNetCore.Mvc;

namespace BookHotelAnalyses.Controllers
{
    [ApiController]
    [Route("/")]
    public class HomeController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetHome()
        {
            var appName = _configuration.GetSection("ApplicationSettings")["ApiName"];
            return Ok(appName);
        }
    }
}