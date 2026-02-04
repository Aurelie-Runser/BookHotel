using System.Net.Http;
using System.Text;
using System.Xml.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BookHotelApi.DTOs;
using BookHotelApi.Services;
using Microsoft.IdentityModel.Tokens;
using BookHotelApi.Utils;

namespace BookHotelApi.Controllers
{
    [ApiController]
    // [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
    [Route("analyses")]
    public class AnalysesController : ControllerBase
    {
        private readonly AnalysesService _analysesService;

        public AnalysesController(AnalysesService analysesService)
        {
            _analysesService = analysesService;
        }

        [HttpGet("revenue-monthly")]
        public async Task<ActionResult<RevenueMonthlyDto>> GetRevenueMonthly([FromQuery] int? year, [FromQuery] int? month)
        {
            int currentYear = year ?? DateTime.Now.Year;
            int currentMonth = month ?? DateTime.Now.Month;

            var revenueMonthly = await _analysesService.GetRevenueMonthly(currentYear, currentMonth);
            if (revenueMonthly == null)
                return NotFound();

            return Ok(revenueMonthly);
        }

        [HttpGet("when-booking")]
        public async Task<ActionResult<WhenBookingDto>> GetWhenBooking([FromQuery] int? year, [FromQuery] int? month)
        {
            int currentYear = year ?? DateTime.Now.Year;
            int currentMonth = month ?? DateTime.Now.Month;

            var whenBooking = await _analysesService.GetWhenBooking(currentYear, currentMonth);
            if (whenBooking == null)
                return NotFound();

            return Ok(whenBooking);
        }

    }

}