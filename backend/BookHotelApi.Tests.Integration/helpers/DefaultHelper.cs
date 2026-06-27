using BookHotelApi.Data;
using BookHotelApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BookHotel.IntegrationTests.Helpers
{
    public static class DefaultHelper
    {
        public static User CreateUser(BookHotelApiContext context, string name = "User Default", string role = "Administrateur")
        {
            var adminRole = context.Roles.First(r => r.RoleName == role);

            var normalized = name
                .ToLower()
                .Replace(" ", ".")
                .Replace("é", "e")
                .Replace("è", "e")
                .Replace("ê", "e")
                .Replace("à", "a")
                .Replace("ç", "c");

            var email = $"{normalized}.{Guid.NewGuid():N}@test.fr";

            User user = new User
            {
                UserLastname = name,
                UserFirstname = "Firstname Default",
                UserEmail = email,
                UserPassword = BCrypt.Net.BCrypt.HashPassword("password123!"),
                UserRoleId = adminRole.RoleId
            };

            context.Users.Add(user);
            context.SaveChanges();

            return user;
        }

        public static Room CreateRoom(BookHotelApiContext context, string name = "Room Default", bool isOpen = true)
        {
            Room room = new Room
            {
                RoomName = name,
                RoomDescription = "Description",
                RoomPrice = 100,
                RoomCapacity = 2,
                RoomStar = 3,
                RoomIsOpen = isOpen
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

        // Helper : date lisible
        public static DateOnly DateInDays(int daysFromNow)
            => DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(daysFromNow));

        public static Booking CreateBooking(BookHotelApiContext context, int userId, int roomId, int day)
        {
            Booking booking = new Booking
            {
                BookingStartDate = DateInDays(day),
                BookingEndDate = DateInDays(day + 2),
                BookingRoomId = roomId,
                BookingUserId = userId,
            };

            context.Bookings.Add(booking);
            context.SaveChanges();

            Console.WriteLine(booking.BookingId);
            return booking;
        }

        public static void AddExtrasToBooking(BookHotelApiContext context, int bookingId, params int[] extrasId)
        {
            foreach (var extraId in extrasId)
            {
                var associate = new Associate
                {
                    AssociateBookingId = bookingId,
                    AssociateExtraId = extraId
                };

                context.Associates.Add(associate);
            }

            context.SaveChanges();
        }

    }
}

public class TestUserContext
{
    public int UserId { get; set; }
    public string RoleName { get; set; } = default!;
}
