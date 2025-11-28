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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Booking → User
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.BookingUser)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.BookingUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Booking → Room
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.BookingRoom)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.BookingRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Associate → Booking
            modelBuilder.Entity<Associate>()
                .HasOne(a => a.Booking)
                .WithMany(b => b.Associates)
                .HasForeignKey(a => a.AssociateBookingId)
                .OnDelete(DeleteBehavior.Cascade);

            // Associate → Extra
            modelBuilder.Entity<Associate>()
                .HasOne(a => a.Extra)
                .WithMany(e => e.Associates)
                .HasForeignKey(a => a.AssociateExtraId)
                .OnDelete(DeleteBehavior.SetNull); // nullable
        }

    }
}