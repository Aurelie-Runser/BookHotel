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

        [Authorize]
        [HttpGet]
        public IActionResult GetBookings()
        {
            var userId = User.GetUserIdFromToken();
            var isAdmin = User.IsInRole(Roles.Administrateur) || User.IsInRole(Roles.Responsable);

            var bookings = isAdmin 
                ? _bookingService.GetBookings() 
                : _bookingService.GetBookingsByUserId(userId);

            if (bookings.IsNullOrEmpty())
                return NoContent();

            return Ok(bookings);
        }

        [Authorize]
        [HttpGet("{bookingId}")]
        public IActionResult GetBookingById(int bookingId)
        {
            var userId = User.GetUserIdFromToken();
            var isAdmin = User.IsInRole(Roles.Administrateur) || User.IsInRole(Roles.Responsable);

            var booking = _bookingService.GetBookingById(bookingId);
            if (booking == null)
                return NotFound();

            if (!isAdmin && booking.BookingUserId != userId)
                return Forbid();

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
            var isAdmin = User.IsInRole(Roles.Administrateur) || User.IsInRole(Roles.Responsable);

            var existingBooking = _bookingService.GetBookingById(bookingUpdate.BookingId);
            if (existingBooking == null)
                return NotFound();

            if (!isAdmin && existingBooking.BookingUserId != userId)
                return Forbid();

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
    }
}