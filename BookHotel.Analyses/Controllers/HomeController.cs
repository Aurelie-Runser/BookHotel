using Microsoft.AspNetCore.Mvc;
using BookHotelAnalyses.DTOs;
using BookHotelAnalyses.Services;

namespace BookHotelAnalyses.Controllers
{
    [ApiController]
    [Route("/")]
    public class HomeController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        private readonly RevenueMonthlyService _revenuMonthlyService;

        public HomeController(IConfiguration configuration, RevenueMonthlyService revenuMonthlyService)
        {
            _configuration = configuration;
            _revenuMonthlyService = revenuMonthlyService;
        }

        [HttpGet]
        public IActionResult GetHome()
        {
            var appName = _configuration.GetSection("ApplicationSettings")["ApiName"];
            return Ok(appName);
        }

        [HttpGet("revenue-monthly")]
        public ActionResult<List<RevenueMonthlyDto>> GetRevenueMonthly([FromQuery] int year, [FromQuery] int month)
        {
            var revenueMonthly = _revenuMonthlyService.GetRevenueMonthly(year, month);
            if (!revenueMonthly.Any())
                return NoContent();

            return Ok(revenueMonthly);
        }
    }
}