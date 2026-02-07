using Microsoft.EntityFrameworkCore;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Models;
using BookHotelAnalyses.Responses;

namespace BookHotelAnalyses.Repository
{
    public class RevenuesMonthlyRepo
    {
        private readonly BookHotelAnalysesContext _context;

        public RevenuesMonthlyRepo(BookHotelAnalysesContext context)
        {
            _context = context;
        }

        public List<RevenuesMonthlyResponse> GetRevenuesMonthly(int year)
        {
            var yearStart = new DateOnly(year, 1, 1);
            var yearEnd   = new DateOnly(year, 12, 31);

            var monthlyRevenue = _context.Bookings
                .Include(b => b.BookingRoom)
                .AsEnumerable()
                .SelectMany(b =>
                {
                    var start = b.BookingStartDate < yearStart ? yearStart : b.BookingStartDate;
                    var end = b.BookingEndDate > yearEnd ? yearEnd : b.BookingEndDate;

                    if (start > end)
                        return Enumerable.Empty<(int Month, decimal Price)>();

                    return Enumerable.Range(0, end.DayNumber - start.DayNumber + 1)
                        .Select(offset =>
                        {
                            var day = start.AddDays(offset);
                            return (Month: day.Month, Price: b.BookingRoom!.RoomPrice);
                        });
                })
                .GroupBy(x => x.Month)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Price)
                );
            
            if ( !monthlyRevenue.Any() )
            {
                return null;
            }

            return Enumerable.Range(1, 12)
                .Select(month => new RevenuesMonthlyResponse
                {
                    Month = month,
                    Revenue = monthlyRevenue.TryGetValue(month, out var revenue)
                        ? revenue
                        : 0m
                })
                .ToList();


        }

    }
}
