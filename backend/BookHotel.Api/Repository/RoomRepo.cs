using BookHotelApi.Data;
using BookHotelApi.Models;
using BookHotelApi.Repository.Interface;
using BookHotelApi.Repository;

namespace BookHotelApi.Repository
{
    public class RoomRepo : IRoomRepo
    {
        private readonly BookHotelApiContext _context;

        public RoomRepo(BookHotelApiContext context)
        {
            _context = context;
        }

        public List<Room>? GetRooms()
        {
            return _context.Rooms.ToList();
        }

        public List<Room>? GetAvailableRooms()
        {
            return _context.Rooms.Where(r => r.RoomIsOpen).ToList();
        }

        public Room? GetRoomById(int roomId)
        {
            return _context.Rooms.FirstOrDefault(r => r.RoomId == roomId);
        }

        public Room? GetAvailableRoomById(int roomId)
        {
            return _context.Rooms.FirstOrDefault(r => r.RoomId == roomId && r.RoomIsOpen);
        }

        public bool IsSameNameExists(string roomName, int? roomId = null)
        {
            return _context.Rooms.Any(e =>
                e.RoomName == roomName &&
                (!roomId.HasValue || e.RoomId != roomId.Value)
            );
        }

        public int AddRoom(Room roomAdd)
        {
            try
            {
                _context.Rooms.Add(roomAdd);
                _context.SaveChanges();

                return roomAdd.RoomId;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la création de la chambre.", ex);
            }
        }

        public void UpdateRoom(Room room)
        {
            try
            {
                _context.Rooms.Update(room);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la mise à jour de la chambre.", ex);
            }
        }

        public void DeleteRoom(Room room)
        {
            try
            {
                _context.Rooms.Remove(room);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Une erreur a été rencontrée lors de la suppression de la chambre.", ex);
            }
        }
    }
}