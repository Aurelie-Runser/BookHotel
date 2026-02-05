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

        public async Task<RoomsBookedMonthlyDto?> GetRoomsBookedMonthly(int year)
        {
            var parameters = new Dictionary<string, object>
            {
                { "year", year }
            };

            var xdoc = await _soapHelper.RequeteSOAP("GetRoomsBookedMonthly", parameters);

            if (xdoc == null)
                return null;

            var roomsMonthly = xdoc
                .Descendants(nsDto + "RoomMonthlyDto")
                .Select(room => new RoomMonthlyDto
                {
                    RoomName = (string?)room.Element(nsDto + "RoomName") ?? string.Empty,

                    Months = room
                        .Descendants(nsDto + "MonthBookingDto")
                        .Select(month => new MonthBookingDto
                        {
                            Month = (int?)month.Element(nsDto + "Month") ?? 0,
                            BookedDays = (int?)month.Element(nsDto + "BookedDays") ?? 0,
                        })
                        .ToList()
                })
                .OrderBy(room => room.RoomName)
                .ToList();


            return new RoomsBookedMonthlyDto
            {
                Year = year,
                RoomsMonthly = roomsMonthly.Any() ? roomsMonthly : null
            };
        }

        public async Task<ExtrasSelectedMonthlyDto?> GetExtrasSelectedMonthly(int year)
        {
            var parameters = new Dictionary<string, object>
            {
                { "year", year }
            };

            var xdoc = await _soapHelper.RequeteSOAP("GetExtrasSelectedMonthly", parameters);

            if (xdoc == null)
                return null;

            var extras = xdoc
                .Descendants(nsDto + "ExtrasSelectedDto")
                .Select(extra => new ExtrasSelectedDto
                {
                    Month = (int?)extra.Element(nsDto + "Month") ?? 0,
                    NbrSelected = (int?)extra.Element(nsDto + "NbrSelected") ?? 0,
                })
                .OrderBy(extra => extra.Month)
                .ToList();


            return new ExtrasSelectedMonthlyDto
            {
                Year = year,
                Extras = extras.Any() ? extras : null
            };
        }

    }
}