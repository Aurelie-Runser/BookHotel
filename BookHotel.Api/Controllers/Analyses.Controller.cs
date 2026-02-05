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
        public async Task<ActionResult<RevenuesMonthlyDto>> GetRevenuesMonthly([FromQuery] int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;

            var RevenuesMonthly = await _analysesService.GetRevenuesMonthly(currentYear);
            if (RevenuesMonthly == null)
                return NotFound();

            return Ok(RevenuesMonthly);
        }

        [HttpGet("when-booking")]
        public async Task<ActionResult<WhenBookingDto>> GetWhenBooking([FromQuery] int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;

            var whenBooking = await _analysesService.GetWhenBooking(currentYear);
            if (whenBooking == null)
                return NotFound();

            return Ok(whenBooking);
        }

    }

}