using Microsoft.EntityFrameworkCore;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Models;
using BookHotelAnalyses.Responses;

namespace BookHotelAnalyses.Repository
{
    public class ExtrasSelectedMonthlyRepo
    {
        private readonly BookHotelAnalysesContext _context;

        public ExtrasSelectedMonthlyRepo(BookHotelAnalysesContext context)
        {
            _context = context;
        }

        public List<ExtrasSelectedMonthlyResponse> GetExtrasSelectedMonthly(int year)
        {
            var yearStart = new DateOnly(year, 1, 1);
            var yearEnd = new DateOnly(year, 12, 31);

            // Récupération des "Extras" via les Associates liés aux Bookings dans l'année
            var extrasSelected = _context.Bookings
                .Include(b => b.Associates)
                    .ThenInclude(a => a.Extra)
                .AsEnumerable() // passage en mémoire pour DateOnly et calcul côté C#
                .Where(b =>
                    b.BookingStartDate <= yearEnd &&
                    b.BookingEndDate >= yearStart
                )
                .SelectMany(b =>
                {
                    // On ne compte que les jours dans l'année concernée
                    var start = b.BookingStartDate < yearStart ? yearStart : b.BookingStartDate;
                    var end = b.BookingEndDate > yearEnd ? yearEnd : b.BookingEndDate;

                    if (start > end)
                        return Enumerable.Empty<(int Month, int Count)>();

                    // Pour chaque jour de la réservation, compter les extras
                    return Enumerable.Range(0, end.DayNumber - start.DayNumber + 1)
                        .SelectMany(offset =>
                        {
                            var day = start.AddDays(offset);
                            return b.Associates.Select(a => (Month: day.Month, Count: 1));
                        });
                })

                 .GroupBy(x => x.Month)
                .ToDictionary(
                    g => g.Key,
                    g => g.Sum(x => x.Count)
                );

            // Si aucune sélection d'extras, retourner null
            if (!extrasSelected.Any())
                return null;

            // Génération de la liste complète des 12 mois
            return Enumerable.Range(1, 12)
                .Select(month => new ExtrasSelectedMonthlyResponse
                {
                    Month = month,
                    NbrSelected = extrasSelected.TryGetValue(month, out var count) ? count : 0
                })
                .ToList();
        }
    }
}
