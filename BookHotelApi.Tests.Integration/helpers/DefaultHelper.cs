using BookHotelApi.Data;
using BookHotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHotel.IntegrationTests.Helpers
{
    public static class DefaultHelper
    {
        public static Room CreateRoom(BookHotelApiContext context, string name = "Room Default")
        {
            var room = new Room
            {
                RoomName = name,
                RoomDescription = "Description",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = true
            };

            context.Rooms.Add(room);
            context.SaveChanges();

            return room;
        }
    }
}
