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
                .Select(room => new RoomRevenueDto
                {
                    RoomName = (string?)room.Element(nsDto + "RoomName") ?? "",
                    Revenue = (decimal?)room.Element(nsDto + "Revenue") ?? 0,
                    Days = (int?)room.Element(nsDto + "Days") ?? 0
                })
                .ToList();

            return new RevenueMonthlyDto
            {
                Year = year,
                Month = month,
                Rooms = rooms.Any() ? rooms : null
            };
        }

        public async Task<WhenBookingDto?> GetWhenBooking(int year, int month)
        {
            var parameters = new Dictionary<string, object>
            {
                { "year", year },
                { "month", month }
            };

            var xdoc = await _soapHelper.RequeteSOAP("GetWhenBooking", parameters);

            if (xdoc == null)
                return null;

            var roomsBooked = xdoc
                .Descendants(nsDto + "RoomsBookedDto")
                .Select(room => new RoomsBookedDto
                {
                    RoomName = (string?)room.Element(nsDto + "RoomName") ?? string.Empty,

                    BookingsDates = room
                        .Descendants(nsDto + "BookingsOfRoomsDto")
                        .Select(booking => new BookingsOfRoomsDto
                        {
                            BookingStartDate = DateOnly.FromDateTime(
                                DateTime.Parse(
                                    (string?)booking.Element(nsDto + "BookingStartDate") 
                                    ?? throw new Exception("BookingStartDate manquante")
                                )
                            ),
                            BookingEndDate = DateOnly.FromDateTime(
                                DateTime.Parse(
                                    (string?)booking.Element(nsDto + "BookingEndDate") 
                                    ?? throw new Exception("BookingEndDate manquante")
                                )
                            )
                        })
                        .ToList()
                })
                .ToList();


            return new WhenBookingDto
            {
                Year = year,
                Month = month,
                RoomsBooked = roomsBooked.Any() ? roomsBooked : null
            };
        }

    }
}