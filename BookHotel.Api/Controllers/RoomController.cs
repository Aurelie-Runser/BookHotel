using Microsoft.AspNetCore.Mvc;
using BookHotelApi.Models;
using BookHotelApi.DTOs;
using BookHotelApi.Services;
using Microsoft.AspNetCore.Authorization;
using BookHotelApi.Utils;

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
        public IActionResult GetRooms([FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, 
                                       [FromQuery] int? minCapacity, [FromQuery] int? maxCapacity,
                                       [FromQuery] int? minStar, [FromQuery] int? maxStar, 
                                       [FromQuery] string? roomName, [FromQuery] bool? admin)
        {
            if (admin == true)
            {
                var allRooms = _roomService.GetRooms();
                if (allRooms == null)
                    return NotFound();

                return Ok(allRooms);
            }

            if (minPrice.HasValue || maxPrice.HasValue || minCapacity.HasValue || 
                maxCapacity.HasValue || minStar.HasValue || maxStar.HasValue || !string.IsNullOrWhiteSpace(roomName))
            {
                var filteredRooms = _roomService.GetRoomsWithFilters(minPrice, maxPrice, minCapacity, maxCapacity, minStar, maxStar, roomName);
                if (filteredRooms == null)
                    return NotFound();

                return Ok(filteredRooms);
            }

            var rooms = _roomService.GetAvailableRooms();
            if (rooms == null)
                return NotFound();

            return Ok(rooms);
        }

        [HttpGet("{room_id}")]
        public IActionResult GetRoomById(int room_id, [FromQuery] bool? admin)
        {
            if (admin == true)
            {
                var roomAdmin = _roomService.GetRoomById(room_id);
                if (roomAdmin == null)
                    return NotFound();

                return Ok(roomAdmin);
            }

            var room = _roomService.GetAvailableRoomById(room_id);
            if (room == null)
                return NotFound();

            return Ok(room);
        }

        [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
        [HttpPost]
        public IActionResult AddRoom([FromBody] RoomCreateDto roomAdd)
        {
            var room = RoomMapper.ToRoomEntity(roomAdd);
            _roomService.AddRoom(room);

            return Created($"/room/{room.RoomId}", new { room_id = room.RoomId });
        }

        [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
        [HttpPut("{room_id}")]
        public IActionResult UpdateRoom(int room_id, [FromBody] RoomUpdateDto roomUpdate)
        {
            _roomService.UpdateRoom(room_id, roomUpdate);

            return NoContent();
        }

        [Authorize(Roles = $"{Roles.Responsable},{Roles.Administrateur}")]
        [HttpDelete("{room_id}")]
        public IActionResult DeleteRoom(int room_id)
        {
            _roomService.DeleteRoom(room_id);

            return NoContent();
        }
    }
}