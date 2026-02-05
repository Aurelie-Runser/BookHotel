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

        public DbSet<Room> Rooms { get; set; }
        public DbSet<Extra> Extras { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Associate> Associates { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Booking → Room
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.BookingRoom)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.BookingRoomId);

            // Associate → Booking
            modelBuilder.Entity<Associate>()
                .HasOne(a => a.Booking)
                .WithMany(b => b.Associates)
                .HasForeignKey(a => a.AssociateBookingId);

            // Associate → Extra
            modelBuilder.Entity<Associate>()
                .HasOne(a => a.Extra)
                .WithMany(e => e.Associates)
                .HasForeignKey(a => a.AssociateExtraId);

        }
    }
}