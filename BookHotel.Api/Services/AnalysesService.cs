using System.Net.Http;
using System.Text;
using System.Xml.Linq;
using BookHotelApi.DTOs;
// using BookHotelApi.Utils;
using OpenTelemetry.Trace;
using ServiceReference;

namespace BookHotelApi.Services
{
    public class AnalysesService
    {
        private readonly AnalysesServiceClient _client;

        public AnalysesService()
        {
            _client = new AnalysesServiceClient(
                AnalysesServiceClient.EndpointConfiguration.BasicHttpBinding_IAnalysesService,
                Environment.GetEnvironmentVariable("SERVICE_ANALYSES_URL") + "AnalysesService.svc"
            );
        }

        public async Task<RevenuesMonthlyDto> GetRevenuesMonthly(int? year)
        {
            try
            {
                int currentYear = year ?? DateTime.Now.Year;

                var revenuesArray = await _client.GetRevenuesMonthlyAsync(currentYear);

                List<RevenuesMonthlyResponse> revenues = (revenuesArray ?? Array.Empty<RevenuesMonthlyResponse>()).ToList();

                var revenuesMonthly =  new RevenuesMonthlyDto
                {
                    Year = currentYear,
                    Revenues = revenues.Any() ? revenues : null
                };

                return revenuesMonthly;
            }
            catch (Exception ex)
            {
                // Console.WriteLine(ex.ToString());
                throw;
            }
        }

        public async Task<RoomsBookedMonthlyDto> GetRoomsBookedMonthly(int? year)
        {
            try
            {
                int currentYear = year ?? DateTime.Now.Year;

                var roomsArray = await _client.GetRoomsBookedMonthlyAsync(currentYear);

                List<RoomsBookedMonthlyResponse> rooms = (roomsArray ?? Array.Empty<RoomsBookedMonthlyResponse>()).ToList();

                var roomsBookedMonthly =  new RoomsBookedMonthlyDto
                {
                    Year = currentYear,
                    RoomsMonthly = rooms.Any() ? rooms : null
                };

                return roomsBookedMonthly;
            }
            catch (Exception ex)
            {
                // Console.WriteLine(ex.ToString());
                throw;
            }
        }

        public async Task<ExtrasSelectedMonthlyDto> GetExtrasSelectedMonthly(int? year)
        {
           
            try
            {
                int currentYear = year ?? DateTime.Now.Year;

                var extrasArray = await _client.GetExtrasSelectedMonthlyAsync(currentYear);

                List<ExtrasSelectedMonthlyResponse> extras = (extrasArray ?? Array.Empty<ExtrasSelectedMonthlyResponse>()).ToList();

                var extrasSelecteddMonthly =  new ExtrasSelectedMonthlyDto
                {
                    Year = currentYear,
                    Extras = extras.Any() ? extras : null
                };

                return extrasSelecteddMonthly;
            }
            catch (Exception ex)
            {
                // Console.WriteLine(ex.ToString());
                throw;
            }

        }

        public async Task<ExtrasBookedMonthlyDto> GetExtrasBookedMonthly(int? year)
        {
            try
            {
                int currentYear = year ?? DateTime.Now.Year;

                var extrasArray = await _client.GetExtrasBookedMonthlyAsync(currentYear);

                List<ExtrasBookedMonthlyResponse> extras = (extrasArray ?? Array.Empty<ExtrasBookedMonthlyResponse>()).ToList();

                var extrasBookedMonthly = new ExtrasBookedMonthlyDto
                {
                    Year = currentYear,
                    ExtrasMonthly = extras.Any() ? extras : null
                };

                return extrasBookedMonthly;
            }
            catch (Exception ex)
            {
                // Console.WriteLine(ex.ToString());
                throw;
            }
        }

    }

}