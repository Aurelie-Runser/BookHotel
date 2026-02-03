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

        public async Task<RevenueMonthlyDto?> GetRevenueMonthly(int year, int month)
        {
            var parameters = new Dictionary<string, object>
            {
                { "year", year },
                { "month", month }
            };

            var xdoc = await _soapHelper.RequeteSOAP("GetRevenueMonthly", parameters);

            if (xdoc == null)
                return null;
            
            var rooms = xdoc.Descendants(nsDto + "RoomRevenueDto")
                .Select(x => new RoomRevenueDto
                {
                    RoomName = (string?)x.Element(nsDto + "RoomName") ?? "",
                    Revenue = (decimal?)x.Element(nsDto + "Revenue") ?? 0,
                    Days = (int?)x.Element(nsDto + "Days") ?? 0
                })
                .ToList();

            return new RevenueMonthlyDto
            {
                Year = year,
                Month = month,
                Rooms = rooms.Any() ? rooms : null
            };
        }

    }
}