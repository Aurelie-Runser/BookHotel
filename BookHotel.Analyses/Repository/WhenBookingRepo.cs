using Microsoft.EntityFrameworkCore;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Models;
using BookHotelAnalyses.DTOs;
using System.Globalization;

namespace BookHotelAnalyses.Repository
{
    public class WhenBookingRepo
    {
        private readonly BookHotelAnalysesContext _context;

        public WhenBookingRepo(BookHotelAnalysesContext context)
        {
            _context = context;
        }

        public List<RoomsWeeksDto> GetWhenBooking(int year)
        {
            var yearStart = new DateOnly(year, 1, 1);
            var yearEnd = new DateOnly(year, 12, 31);

            var bookings = _context.Bookings
                .Include(b => b.BookingRoom)
                .Where(b =>
                    b.BookingStartDate <= yearEnd &&
                    b.BookingEndDate >= yearStart
                )
                .AsEnumerable();

            var calendar = CultureInfo.InvariantCulture.Calendar;

            return bookings
                .SelectMany(b =>
                {
                    var start = b.BookingStartDate < yearStart ? yearStart : b.BookingStartDate;
                    var end = b.BookingEndDate > yearEnd ? yearEnd : b.BookingEndDate;

                    return Enumerable.Range(0, end.DayNumber - start.DayNumber + 1)
                        .Select(offset =>
                        {
                            var day = start.AddDays(offset).ToDateTime(TimeOnly.MinValue);
                            var week = calendar.GetWeekOfYear(
                                day,
                                CalendarWeekRule.FirstFourDayWeek,
                                DayOfWeek.Monday
                            );

                            return new
                            {
                                b.BookingRoom!.RoomName,
                                WeekNumber = week
                            };
                        });
                })
                .GroupBy(x => new { x.RoomName, x.WeekNumber })
                .Select(g => new
                {
                    g.Key.RoomName,
                    g.Key.WeekNumber,
                    BookedDays = g.Count()
                })
                .GroupBy(x => x.RoomName)
                .Select(room => new RoomsWeeksDto
                {
                    RoomName = room.Key,
                    Weeks = room
                        .OrderBy(w => w.WeekNumber)
                        .Select(w => new WeekBookingDto
                        {
                            WeekNumber = w.WeekNumber,
                            BookedDays = w.BookedDays
                        })
                        .ToList()
                })
                .ToList();
        }
    }
}
