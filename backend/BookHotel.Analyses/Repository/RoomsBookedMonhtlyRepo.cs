using Microsoft.EntityFrameworkCore;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Models;
using BookHotelAnalyses.Responses;
using System.Globalization;

namespace BookHotelAnalyses.Repository
{
    public class RoomsBookedMonthlyRepo
    {
        private readonly BookHotelAnalysesContext _context;

        public RoomsBookedMonthlyRepo(BookHotelAnalysesContext context)
        {
            _context = context;
        }

        public List<RoomsBookedMonthlyResponse>? GetRoomsBookedMonthly(int year)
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
            
            if( !bookings.Any() )
            {
                return null;
            }

            // Décomposer les réservations en jours
            var bookingDays = bookings
                .SelectMany(b =>
                {
                    var start = b.BookingStartDate < yearStart ? yearStart : b.BookingStartDate;
                    var end = b.BookingEndDate > yearEnd ? yearEnd : b.BookingEndDate;

                    return Enumerable.Range(0, end.DayNumber - start.DayNumber + 1)
                        .Select(offset =>
                        {
                            var day = start.AddDays(offset);

                            return new
                            {
                                b.BookingRoom!.RoomName,
                                Month = day.Month,
                                Day = day
                            };
                        });
                });

            // Groupement Chambre + Mois
            var grouped = bookingDays
                .GroupBy(x => new { x.RoomName, x.Month })
                .Select(g => new
                {
                    g.Key.RoomName,
                    g.Key.Month,
                    BookedDays = g.Select(x => x.Day).Distinct().Count()
                })
                .ToList();

            // Liste des chambres
            var rooms = _context.Rooms
                .Select(r => r.RoomName)
                .ToList();

            // Construction finale (12 mois garantis pour chaque chambre)
            var result = rooms.Select(roomName => new RoomsBookedMonthlyResponse
            {
                RoomName = roomName,
                Months = Enumerable.Range(1, 12)
                    .Select(month => new MonthOfRoomsBookedResponses
                    {
                        Month = month,
                        BookedDays = grouped
                            .Where(g => g.RoomName == roomName && g.Month == month)
                            .Select(g => g.BookedDays)
                            .FirstOrDefault()
                    })
                    .ToList()
            }).ToList();

            return result;
        }

    }
}
