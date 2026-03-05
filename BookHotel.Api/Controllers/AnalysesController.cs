using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Services;
using BookHotelApi.DTOs;
using BookHotelApi.Utils;
using Microsoft.AspNetCore.Authorization;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
    [Route("analyses")]
    public class AnalysesController : ControllerBase
    {
        private readonly AnalysesService _analysesService;

        public AnalysesController(AnalysesService analysesService)
        {
            _analysesService = analysesService;
        }

        [HttpGet("revenues-monthly")]
        public async Task<ActionResult<RevenuesMonthlyDto>> GetRevenuesMonthly([FromQuery] int? year)
        {
            var RevenuesMonthly = await _analysesService.GetRevenuesMonthly(year);
            if (RevenuesMonthly == null)
                return NotFound();

            return Ok(RevenuesMonthly);
        }

        [HttpGet("rooms-booked-monthly")]
        public async Task<ActionResult<RoomsBookedMonthlyDto>> GetRoomsBookedMonthly([FromQuery] int? year)
        {
            var roomsBookedMonthly = await _analysesService.GetRoomsBookedMonthly(year);
            if (roomsBookedMonthly == null)
                return NotFound();

            return Ok(roomsBookedMonthly);
        }

        [HttpGet("extras-selected-monthly")]
        public async Task<ActionResult<ExtrasSelectedMonthlyDto>> GetExtrasSelectedMonthly([FromQuery] int? year)
        {
            var extrasSelecteMonthly = await _analysesService.GetExtrasSelectedMonthly(year);
            if (extrasSelecteMonthly == null)
                return NotFound();

            return Ok(extrasSelecteMonthly);
        }

        [HttpGet("all")]
        public async Task<ActionResult<AllAnalysesDto>> GetAllAnalyses([FromQuery] int? year)
        {
            var allAnalyses = await _analysesService.GetAllAnalyses(year);
            if (allAnalyses == null)
                return NotFound();

            return Ok(allAnalyses);
        }

        [HttpGet("extras-booked-monthly")]
        public async Task<ActionResult<ExtrasBookedMonthlyDto>> GetExtrasBookedMonthly([FromQuery] int? year)
        {
            var extrasBookedMonthly = await _analysesService.GetExtrasBookedMonthly(year);
            if (extrasBookedMonthly == null)
                return NotFound();

            return Ok(extrasBookedMonthly);
        }

    }

}