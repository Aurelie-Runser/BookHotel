using System.Net.Http;
using System.Text;
using System.Xml.Linq;
using BookHotelApi.DTOs;
using BookHotelApi.Utils;
using OpenTelemetry.Trace;

namespace BookHotelApi.Services
{
    public class AnalysesService
    {
        private readonly XNamespace nsDto = "http://schemas.datacontract.org/2004/07/BookHotelAnalyses.DTOs";
        private readonly SoapHelper _soapHelper;

        public AnalysesService(SoapHelper soapHelper)
        {
            _soapHelper = soapHelper;
        }

        public async Task<RevenuesMonthlyDto?> GetRevenuesMonthly(int year)
        {
            var parameters = new Dictionary<string, object>
            {
                { "year", year }
            };

            var xdoc = await _soapHelper.RequeteSOAP("GetRevenuesMonthly", parameters);

            if (xdoc == null)
                return null;

            var revenues = xdoc.Descendants(nsDto + "RevenueDto")
                .Select(revenue => new RevenueDto
                {
                    Month = (int?)revenue.Element(nsDto + "MonthDays") ?? 0,
                    Revenue = (decimal?)revenue.Element(nsDto + "Revenue") ?? 0,
                })
                .OrderBy(revenue => revenue.Month)
                .ToList();

            return new RevenuesMonthlyDto
            {
                Year = year,
                Revenues = revenues.Any() ? revenues : null
            };
        }

        public async Task<WhenBookingDto?> GetWhenBooking(int year)
        {
            var parameters = new Dictionary<string, object>
            {
                { "year", year }
            };

            var xdoc = await _soapHelper.RequeteSOAP("GetWhenBooking", parameters);

            if (xdoc == null)
                return null;

            var roomsWeeks = xdoc
                .Descendants(nsDto + "RoomsWeeksDto")
                .Select(room => new RoomsWeeksDto
                {
                    RoomName = (string?)room.Element(nsDto + "RoomName") ?? string.Empty,

                    Weeks = room
                        .Descendants(nsDto + "WeekBookingDto")
                        .Select(week => new WeekBookingDto
                        {
                            WeekNumber = (int?)week.Element(nsDto + "WeekNumber") ?? 0,
                            BookedDays = (int?)week.Element(nsDto + "BookedDays") ?? 0,
                        })
                        .ToList()
                })
                .OrderBy(room => room.RoomName)
                .ToList();


            return new WhenBookingDto
            {
                Year = year,
                RoomsWeeks = roomsWeeks.Any() ? roomsWeeks : null
            };
        }

    }
}