using System.ServiceModel;
using BookHotelApi.DTOs;
using ServiceReference;

namespace BookHotelApi.Services
{
    public class AnalysesService
    {
        private readonly AnalysesServiceClient _client;

        public AnalysesService(IWebHostEnvironment env)
        {
            var baseUrl = Environment.GetEnvironmentVariable("SERVICE_ANALYSES_URL");

            if (env.IsDevelopment())
            {
                _client = new AnalysesServiceClient(
                    AnalysesServiceClient.EndpointConfiguration.BasicHttpBinding_IAnalysesService,
                    baseUrl + "AnalysesService.svc"
                );
            }
            else
            {
                var binding = new BasicHttpsBinding();
                binding.MaxReceivedMessageSize = int.MaxValue;
                binding.ReaderQuotas = System.Xml.XmlDictionaryReaderQuotas.Max;

                var endpoint = new EndpointAddress(baseUrl + "AnalysesService.svc");

                _client = new AnalysesServiceClient(binding, endpoint);
            }
        }
        public async Task<RevenuesMonthlyDto> GetRevenuesMonthly(int? year)
        {
            try
            {
                int currentYear = year ?? DateTime.Now.Year;

                var revenuesArray = await _client.GetRevenuesMonthlyAsync(currentYear);

                List<RevenuesMonthlyResponse> revenues = (revenuesArray ?? Array.Empty<RevenuesMonthlyResponse>()).ToList();

                var revenuesMonthly = new RevenuesMonthlyDto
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

                var roomsBookedMonthly = new RoomsBookedMonthlyDto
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

                var extrasSelecteddMonthly = new ExtrasSelectedMonthlyDto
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

        public async Task<AllAnalysesDto> GetAllAnalyses(int? year)
        {
            try
            {
                int currentYear = year ?? DateTime.Now.Year;

                var result = await _client.GetAllAnalysesAsync(currentYear);

                var allAnalyses = new AllAnalysesDto
                {
                    Year = currentYear,
                    Revenues = (result.Revenues ?? Array.Empty<RevenuesMonthlyResponse>()).ToList() is var rev && rev.Any() ? rev : null,
                    RoomsBooked = (result.RoomsBooked ?? Array.Empty<RoomsBookedMonthlyResponse>()).ToList() is var rooms && rooms.Any() ? rooms : null,
                    ExtrasSelected = (result.ExtrasSelected ?? Array.Empty<ExtrasSelectedMonthlyResponse>()).ToList() is var sel && sel.Any() ? sel : null,
                    ExtrasBooked = (result.ExtrasBooked ?? Array.Empty<ExtrasBookedMonthlyResponse>()).ToList() is var booked && booked.Any() ? booked : null
                };

                return allAnalyses;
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