using BookHotelApi.Data;
using BookHotelApi.Models;

namespace BookHotelApi.Repository
{
    public class RoomRepo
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

        public List<Room>? GetRoomsWithFilters(decimal? minPrice, decimal? maxPrice, int? minCapacity, int? maxCapacity, int? minStar, int? maxStar, string? roomName)
        {
            var query = _context.Rooms.Where(r => r.RoomIsOpen).AsQueryable();

            if (minPrice.HasValue)
                query = query.Where(r => r.RoomPrice >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(r => r.RoomPrice <= maxPrice.Value);

            if (minCapacity.HasValue)
                query = query.Where(r => r.RoomCapacity >= minCapacity.Value);

            if (maxCapacity.HasValue)
                query = query.Where(r => r.RoomCapacity <= maxCapacity.Value);

            if (minStar.HasValue)
                query = query.Where(r => r.RoomStar >= minStar.Value);

            if (maxStar.HasValue)
                query = query.Where(r => r.RoomStar <= maxStar.Value);

            if (!string.IsNullOrWhiteSpace(roomName))
                query = query.Where(r => r.RoomName.Contains(roomName));

            return query.ToList();
        }

        public Room? GetRoomById(int roomId)
        {
            var room = _context.Rooms.FirstOrDefault(r => r.RoomId == roomId);
            return room;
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
