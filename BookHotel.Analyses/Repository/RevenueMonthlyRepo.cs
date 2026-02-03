using Microsoft.EntityFrameworkCore;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Models;
using BookHotelAnalyses.DTOs;

namespace BookHotelAnalyses.Repository
{
    public class RevenueMonthlyRepo
    {
        private readonly BookHotelAnalysesContext _context;

        public RevenueMonthlyRepo(BookHotelAnalysesContext context)
        {
            _context = context;
        }

        public List<RoomRevenueDto>? GetRevenueMonthly(int year, int month)
        {
            return _context.Bookings
                .Include(b => b.BookingRoom)
                .AsEnumerable()
                .Where(b => b.BookingStartDate.Year == year && b.BookingStartDate.Month == month)
                .GroupBy(b => new
                {
                    b.BookingRoom!.RoomId,
                    b.BookingRoom.RoomName,
                })
                .Select(g => new RoomRevenueDto
                {
                    RoomName = g.Key.RoomName,
                    Revenue = g.Sum(b =>
                        (b.BookingEndDate.DayNumber - b.BookingStartDate.DayNumber)
                        * b.BookingRoom!.RoomPrice
                    ),
                    Days = g.Sum(b =>
                        b.BookingEndDate.DayNumber - b.BookingStartDate.DayNumber
                    )
                })
                .ToList();
        }

    }
}
