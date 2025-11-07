using BookHotelApi.DTOs;
using BookHotelApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/booking")]
    public class BookingController : ControllerBase
    {
        private readonly BookingService _bookingService;

        public BookingController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        [HttpGet]
        public IActionResult GetBookings()
        {
            var bookings = _bookingService.GetBookings();
            if (bookings == null)
                return NotFound();

            return Ok(bookings);
        }

        [HttpGet("{bookingId}")]
        public IActionResult GetBookingById(int bookingId)
        {
            var booking = _bookingService.GetBookingById(bookingId);
            if (booking == null)
                return NotFound();

            return Ok(booking);
        }

        [HttpPost]
        public IActionResult AddBooking([FromBody] BookingCreateDto bookingAdd)
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });
            // --------------------------------

            var bookingId = _bookingService.AddBooking(bookingAdd);

            return Created($"/booking/{bookingId}", new { bookingId = bookingId });
        }

        [HttpPut]
        public IActionResult UpdateBooking()
        {
            var sentence = "Update Booking";
            return Ok(sentence);
        }

        [HttpDelete("bookingId")]
        public IActionResult DeleteBooking()
        {
            var sentence = "Delete Booking";
            return Ok(sentence);
        }
    }
}