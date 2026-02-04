using Microsoft.EntityFrameworkCore;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Models;
using BookHotelAnalyses.DTOs;

namespace BookHotelAnalyses.Repository
{
    public class WhenBookingRepo
    {
        private readonly BookHotelAnalysesContext _context;

        public WhenBookingRepo(BookHotelAnalysesContext context)
        {
            _context = context;
        }

        public List<RoomsBookedDto> GetWhenBooking(int year, int month)
        {
            var monthStart = new DateOnly(year, month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            return _context.Bookings
                .Include(b => b.BookingRoom)
                .Where(b =>
                    b.BookingStartDate <= monthEnd &&
                    b.BookingEndDate >= monthStart
                )
                .GroupBy(b => new
                {
                    b.BookingRoom!.RoomId,
                    b.BookingRoom.RoomName
                })
                .Select(g => new RoomsBookedDto
                {
                    RoomName = g.Key.RoomName,
                    BookingsDates = g.Select(r => new BookingsOfRoomsDto
                    {
                        BookingStartDate = r.BookingStartDate.ToDateTime(TimeOnly.MinValue),
                        BookingEndDate = r.BookingEndDate.ToDateTime(TimeOnly.MinValue)
                    }).ToList()
                })
                .ToList();
        }

    }
}
