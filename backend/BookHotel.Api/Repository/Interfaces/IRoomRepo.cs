using BookHotelApi.Models;

namespace BookHotelApi.Repository.Interface
{
    public interface IRoomRepo
    {
        List<Room>? GetRooms();
        List<Room>? GetAvailableRooms();

        Room? GetRoomById(int roomId);
        Room? GetAvailableRoomById(int roomId);

        bool IsSameNameExists(string roomName, int? roomId = null);

        int AddRoom(Room roomAdd);

        void UpdateRoom(Room room);

        void DeleteRoom(Room room);
    }
}