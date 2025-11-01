using Microsoft.AspNetCore.Mvc;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/room")]
    public class RoomController : ControllerBase
    {
        // private readonly IConfiguration _configuration;

        public RoomController(IConfiguration configuration)
        {
            // _configuration = configuration;
        }

        [HttpGet]
        public IActionResult GetRooms()
        {
            var sentence = "Get Rooms";
            return Ok(sentence);
        }

        [HttpGet("{room_id}")]
        public IActionResult GetRoomById(int room_id)
        {
            var sentence = $"Get Room by Id  {room_id}";
            return Ok(sentence);
        }

        [HttpPost]
        public IActionResult AddRoom()
        {
            var sentence = "Add Room";
            return Ok(sentence);
        }

        [HttpPut]
        public IActionResult UpdateRoom()
        {
            var sentence = "Update Room";
            return Ok(sentence);
        }

        [HttpDelete("room_id")]
        public IActionResult DeleteRoom(int room_id)
        {
            var sentence = $"Delete Room : {room_id}";
            return Ok(sentence);
        }
    }
}