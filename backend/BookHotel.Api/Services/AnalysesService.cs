using System.ServiceModel;
using BookHotelApi.DTOs;
using ServiceReference;
using Microsoft.Extensions.Caching.Memory;

namespace BookHotelApi.Services
{
    public class AnalysesService
    {
        private readonly AnalysesServiceClient _client;
        private readonly IMemoryCache _cache;

        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(15);

        public AnalysesService(IWebHostEnvironment env, IMemoryCache cache)
        {
            _cache = cache;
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
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_revenues_{currentYear}";

            if (_cache.TryGetValue(cacheKey, out RevenuesMonthlyDto? cached) && cached != null)
                return cached;

            try
            {
                var revenuesArray = await _client.GetRevenuesMonthlyAsync(currentYear);

                List<RevenuesMonthlyResponse> revenues = (revenuesArray ?? Array.Empty<RevenuesMonthlyResponse>()).ToList();

                var revenuesMonthly = new RevenuesMonthlyDto
                {
                    Year = currentYear,
                    Revenues = revenues.Any() ? revenues : null
                };

                _cache.Set(cacheKey, revenuesMonthly, CacheDuration);
                return revenuesMonthly;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<RoomsBookedMonthlyDto> GetRoomsBookedMonthly(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_rooms_booked_{currentYear}";

            if (_cache.TryGetValue(cacheKey, out RoomsBookedMonthlyDto? cached) && cached != null)
                return cached;

            try
            {
                var roomsArray = await _client.GetRoomsBookedMonthlyAsync(currentYear);

                List<RoomsBookedMonthlyResponse> rooms = (roomsArray ?? Array.Empty<RoomsBookedMonthlyResponse>()).ToList();

                var roomsBookedMonthly = new RoomsBookedMonthlyDto
                {
                    Year = currentYear,
                    RoomsMonthly = rooms.Any() ? rooms : null
                };

                _cache.Set(cacheKey, roomsBookedMonthly, CacheDuration);
                return roomsBookedMonthly;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<ExtrasSelectedMonthlyDto> GetExtrasSelectedMonthly(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_extras_selected_{currentYear}";

            if (_cache.TryGetValue(cacheKey, out ExtrasSelectedMonthlyDto? cached) && cached != null)
                return cached;

            try
            {
                var extrasArray = await _client.GetExtrasSelectedMonthlyAsync(currentYear);

                List<ExtrasSelectedMonthlyResponse> extras = (extrasArray ?? Array.Empty<ExtrasSelectedMonthlyResponse>()).ToList();

                var extrasSelecteddMonthly = new ExtrasSelectedMonthlyDto
                {
                    Year = currentYear,
                    Extras = extras.Any() ? extras : null
                };

                _cache.Set(cacheKey, extrasSelecteddMonthly, CacheDuration);
                return extrasSelecteddMonthly;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<AllAnalysesDto> GetAllAnalyses(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_all_{currentYear}";

            if (_cache.TryGetValue(cacheKey, out AllAnalysesDto? cached) && cached != null)
                return cached;

            try
            {
                var result = await _client.GetAllAnalysesAsync(currentYear);

                var allAnalyses = new AllAnalysesDto
                {
                    Year = currentYear,
                    Revenues = (result.Revenues ?? Array.Empty<RevenuesMonthlyResponse>()).ToList() is var rev && rev.Any() ? rev : null,
                    RoomsBooked = (result.RoomsBooked ?? Array.Empty<RoomsBookedMonthlyResponse>()).ToList() is var rooms && rooms.Any() ? rooms : null,
                    ExtrasSelected = (result.ExtrasSelected ?? Array.Empty<ExtrasSelectedMonthlyResponse>()).ToList() is var sel && sel.Any() ? sel : null,
                    ExtrasBooked = (result.ExtrasBooked ?? Array.Empty<ExtrasBookedMonthlyResponse>()).ToList() is var booked && booked.Any() ? booked : null
                };

                _cache.Set(cacheKey, allAnalyses, CacheDuration);
                return allAnalyses;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<ExtrasBookedMonthlyDto> GetExtrasBookedMonthly(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_extras_booked_{currentYear}";

            if (_cache.TryGetValue(cacheKey, out ExtrasBookedMonthlyDto? cached) && cached != null)
                return cached;

            try
            {
                var extrasArray = await _client.GetExtrasBookedMonthlyAsync(currentYear);

                List<ExtrasBookedMonthlyResponse> extras = (extrasArray ?? Array.Empty<ExtrasBookedMonthlyResponse>()).ToList();

                var extrasBookedMonthly = new ExtrasBookedMonthlyDto
                {
                    Year = currentYear,
                    ExtrasMonthly = extras.Any() ? extras : null
                };

                _cache.Set(cacheKey, extrasBookedMonthly, CacheDuration);
                return extrasBookedMonthly;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

    }

}