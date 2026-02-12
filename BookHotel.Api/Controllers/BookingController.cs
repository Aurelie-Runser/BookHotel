using BookHotelApi.DTOs;
using BookHotelApi.Services;
using BookHotelApi.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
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

        [HttpGet("user")]
        public IActionResult GetBookingsByUserId()
        {
            var userId = User.GetUserIdFromToken();

            var bookings = _bookingService.GetBookingsByUserId(userId);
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

        [Authorize]
        [EnableRateLimiting("bookingLimiter")]
        [HttpPost]
        public IActionResult AddBooking([FromBody] BookingCreateDto bookingAdd)
        {
            var userId = User.GetUserIdFromToken();
            
            var bookingId = _bookingService.AddBooking(bookingAdd, userId);

            return Created($"/booking/{bookingId}", new { bookingId = bookingId });
        }

        [Authorize]
        [HttpPut]
        public IActionResult UpdateBooking([FromBody] BookingUpdateDto bookingUpdate)
        {
            var userId = User.GetUserIdFromToken();

            _bookingService.UpdateBooking(bookingUpdate, userId);   
            return NoContent();
        }

        [Authorize]
        [HttpDelete("bookingId")]
        public IActionResult DeleteBooking([FromQuery] int bookingId)
        {
            var userId = User.GetUserIdFromToken();

            _bookingService.DeleteBooking(bookingId, userId);
            return NoContent();
        }

        [Authorize]
        [HttpGet("dates-booked-by-room/roomId")]
        public ActionResult<List<DateOnly>> DatesBookedByRoom([FromQuery] int roomId)
        {
            var datesBookedByRoom = _bookingService.DatesBookedByRoom(roomId);

            return Ok(datesBookedByRoom);
        }
    }
}