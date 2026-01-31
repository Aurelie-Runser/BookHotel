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

        public List<RevenueMonthlyDto>? GetRevenueMonthly()
        {
            return _context.Bookings
                .Include(b => b.BookingRoom)
                .AsEnumerable()
                .GroupBy(b => new
                {
                    b.BookingRoom!.RoomId,
                    b.BookingRoom.RoomName,
                    Year = b.BookingStartDate.Year,
                    Month = b.BookingStartDate.Month
                })
                .Select(g => new RevenueMonthlyDto
                {
                    RoomId = g.Key.RoomId,
                    RoomName = g.Key.RoomName,
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Revenue = g.Sum(b =>
                        (b.BookingEndDate.DayNumber - b.BookingStartDate.DayNumber)
                        * b.BookingRoom!.RoomPrice
                    )
                })
                .OrderBy(r => r.Year)
                .ThenBy(r => r.Month)
                .ThenByDescending(r => r.Revenue)
                .ToList();
        }

    }
}
