using Microsoft.EntityFrameworkCore;
using BookHotelApi.Models;

namespace BookHotelApi.Data
{
    public class BookHotelApiContext : DbContext
    {
        public BookHotelApiContext(DbContextOptions<BookHotelApiContext> options)
            : base(options)
        {
        }

        public DbSet<Associate> Associates { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Extra> Extras { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<User> Users { get; set; }
    }
}