using Microsoft.AspNetCore.Mvc;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/booking")]
    public class BookingController : ControllerBase
    {
        // private readonly IConfiguration _configuration;

        public BookingController(IConfiguration configuration)
        {
            // _configuration = configuration;
        }

        // [HttpGet]
        // public IActionResult GetBookings()
        // {
        //     var sentence = "Get Bookings";
        //     return Ok(sentence);
        // }

        [HttpGet("{booking_id}")]
        public IActionResult GetBookingById(int booking_id)
        {
            var sentence = $"Get Booking by Id : {booking_id}";
            return Ok(sentence);
        }

        [HttpPost]
        public IActionResult AddBooking()
        {
            var sentence = "Add Booking";
            return Ok(sentence);
        }

        [HttpPut]
        public IActionResult UpdateBooking()
        {
            var sentence = "Update Booking";
            return Ok(sentence);
        }

        [HttpDelete("booking_id")]
        public IActionResult DeleteBooking()
        {
            var sentence = "Delete Booking";
            return Ok(sentence);
        }
    }
}