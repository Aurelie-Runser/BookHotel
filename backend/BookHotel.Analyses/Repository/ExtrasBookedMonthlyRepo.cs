using Microsoft.EntityFrameworkCore;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Models;
using BookHotelAnalyses.Responses;

namespace BookHotelAnalyses.Repository
{
    public class ExtrasBookedMonthlyRepo
    {
        private readonly BookHotelAnalysesContext _context;

        public ExtrasBookedMonthlyRepo(BookHotelAnalysesContext context)
        {
            _context = context;
        }

        public List<ExtrasBookedMonthlyResponse>? GetExtrasBookedMonthly(int year)
        {
            var yearStart = new DateOnly(year, 1, 1);
            var yearEnd = new DateOnly(year, 12, 31);

            var bookings = _context.Bookings
                .Include(b => b.Associates)
                    .ThenInclude(a => a.Extra)
                .AsEnumerable()
                .Where(b =>
                    b.BookingStartDate <= yearEnd &&
                    b.BookingEndDate >= yearStart
                );

            if (!bookings.Any())
            {
                return null;
            }

            // Décomposer les réservations en jours, groupées par extra.
            // Même logique de comptage que ExtrasSelectedMonthlyRepo :
            // si un extra est associé à une réservation multi-jours,
            // le count est reporté par jour dans le mois correspondant.
            var extraDays = bookings
                .SelectMany(b =>
                {
                    var start = b.BookingStartDate < yearStart ? yearStart : b.BookingStartDate;
                    var end = b.BookingEndDate > yearEnd ? yearEnd : b.BookingEndDate;

                    if (start > end)
                        return Enumerable.Empty<(int ExtraId, string ExtraName, int Month, DateOnly Day)>();

                    return Enumerable.Range(0, end.DayNumber - start.DayNumber + 1)
                        .SelectMany(offset =>
                        {
                            var day = start.AddDays(offset);
                            return b.Associates
                                .Where(a => a.AssociateExtraId != null && a.Extra != null)
                                .Select(a => (
                                    ExtraId: a.Extra!.ExtraId,
                                    ExtraName: a.Extra.ExtraName,
                                    Month: day.Month,
                                    Day: day
                                ));
                        });
                });

            // Groupement Extra + Mois
            var grouped = extraDays
                .GroupBy(x => new { x.ExtraId, x.ExtraName, x.Month })
                .Select(g => new
                {
                    g.Key.ExtraId,
                    g.Key.ExtraName,
                    g.Key.Month,
                    SelectedCount = g.Count()
                })
                .ToList();

            // Liste de tous les extras connus (même ceux sans réservation)
            var extras = _context.Extras
                .Select(e => new { e.ExtraId, e.ExtraName })
                .ToList();

            // Construction finale (12 mois garantis pour chaque extra)
            var result = extras.Select(extra => new ExtrasBookedMonthlyResponse
            {
                ExtraId = extra.ExtraId,
                ExtraName = extra.ExtraName,
                Months = Enumerable.Range(1, 12)
                    .Select(month => new MonthOfExtrasBookedResponse
                    {
                        Month = month,
                        SelectedCount = grouped
                            .Where(g => g.ExtraId == extra.ExtraId && g.Month == month)
                            .Select(g => g.SelectedCount)
                            .FirstOrDefault()
                    })
                    .ToList()
            }).ToList();

            return result;
        }
    }
}
