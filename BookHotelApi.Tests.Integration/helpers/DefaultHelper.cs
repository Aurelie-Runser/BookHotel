using BookHotelApi.Data;
using BookHotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHotel.IntegrationTests.Helpers
{
    public static class DefaultHelper
    {
        public static Room CreateRoom(BookHotelApiContext context, string name = "Room Default")
        {
            Room room = new Room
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

        public static Extra CreateExtra(BookHotelApiContext context, string name = "Extra Default")
        {
            Extra extra = new Extra
            {
                ExtraName = name,
                ExtraDescription = "Description Default",
                ExtraPrice = 5
            };

            context.Extras.Add(extra);
            context.SaveChanges();

            return extra;
        }
    }
}
