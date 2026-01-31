using Microsoft.EntityFrameworkCore;
using BookHotelAnalyses.Models;

namespace BookHotelAnalyses.Data
{
    public class BookHotelAnalysesContext : DbContext
    {
        public BookHotelAnalysesContext(DbContextOptions<BookHotelAnalysesContext> options)
            : base(options)
        {
        }

        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Room> Rooms { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Booking → Room
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.BookingRoom)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.BookingRoomId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}