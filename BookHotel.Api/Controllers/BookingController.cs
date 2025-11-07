using BookHotelApi.DTOs;
using BookHotelApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/booking")]
    public class BookingController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly BookingService _bookingService;

        public BookingController(UserService userService, BookingService bookingService)
        {
            _userService = userService;
            _bookingService = bookingService;
        }

        [HttpGet]
        public IActionResult GetBookings()
        {
            var bookings = _bookingService.GetBookings();
            if (bookings.IsNullOrEmpty())
                return NoContent();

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

            var bookingId = _bookingService.AddBooking(bookingAdd, userId);

            return Created($"/booking/{bookingId}", new { bookingId = bookingId });
        }

        [HttpPut]
        public IActionResult UpdateBooking([FromBody] BookingUpdateDto bookingUpdate)
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });
            // --------------------------------

            _bookingService.UpdateBooking(bookingUpdate, userId);   
            var sentence = "Update Booking";
            return Ok(sentence);
        }

        [HttpDelete("bookingId")]
        public IActionResult DeleteBooking([FromQuery] int bookingId)
        {
            // GESTION TOKEN TEMPORAIRE ---
            var userIdHeader = Request.Headers["UserId"].ToString();
            if (string.IsNullOrEmpty(userIdHeader))
                return BadRequest(new { message = "ID utilisateur manquant dans le header." });

            if (!int.TryParse(userIdHeader, out int userId))
                return BadRequest(new { message = "ID utilisateur invalide." });
            // --------------------------------

            var user = _userService.GetUserById(userId);
            if (user == null)
                return NotFound(new { message = "Votre compte n'a pas été trouvé." });

            _bookingService.DeleteBooking(bookingId, userId);
            return NoContent();
        }
    }
}