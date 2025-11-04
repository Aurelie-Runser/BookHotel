using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Services;

namespace BookHotelApi.Controllers
{
    [ApiController]
    [Route("/room")]
    public class RoomController : ControllerBase
    {
        private readonly RoomService _roomService;

        public RoomController(RoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public IActionResult GetRooms()
        {
            var rooms = _roomService.GetRooms();
            if (rooms == null)
                return NotFound();

            return Ok(rooms);
        }

        [HttpGet("{room_id}")]
        public IActionResult GetRoomById(int room_id)
        {
            var room = _roomService.GetRoomById(room_id);
            if (room == null)
                return NotFound();

            return Ok(room);
        }

        [HttpPost]
        public IActionResult AddRoom([FromBody] RoomCreateDto roomAdd)
        {
            var room = RoomMapper.ToRoomEntity(roomAdd);
            _roomService.AddRoom(room);

            var sentence = $"Add Room. Id : {room.RoomId}";
            return Ok(sentence);
        }

        [HttpPut("{room_id}")]
        public IActionResult UpdateRoom(int room_id, [FromBody] RoomUpdateDto roomUpdate)
        {
            _roomService.UpdateRoom(room_id, roomUpdate);

            var sentence = $"Update Room : {room_id}";
            return Ok(sentence);
        }

        [HttpDelete("{room_id}")]
        public IActionResult DeleteRoom(int room_id)
        {
            _roomService.DeleteRoom(room_id);

            var sentence = $"Delete Room : {room_id}";
            return Ok(sentence);
        }
    }
}