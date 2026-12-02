using System.ServiceModel;
using BookHotelApi.DTOs;
using ServiceReference;
using Microsoft.Extensions.Caching.Memory;

namespace BookHotelApi.Services
{
    public class AnalysesService
    {
        private readonly ILogger<AnalysesService> _logger;
        private readonly AnalysesServiceClient _client;
        private readonly IMemoryCache _cache;

        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(15);

        public AnalysesService(
            IWebHostEnvironment env,
            IMemoryCache cache,
            ILogger<AnalysesService> logger)
        {
            _cache = cache;
            _logger = logger;

            var baseUrl = Environment.GetEnvironmentVariable("BACKEND_ANALYSES_URL");

            _logger.LogInformation("BH: Initialisation du client d’analyses (tentative de connexion)");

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

            _logger.LogInformation("BH: Client d’analyses initialisé avec succès");
        }

        public async Task<RevenuesMonthlyDto> GetRevenuesMonthly(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_revenues_{currentYear}";

            _logger.LogInformation("BH: tentative récupération revenus {Year}", currentYear);

            if (_cache.TryGetValue(cacheKey, out RevenuesMonthlyDto? cached) && cached != null)
            {
                _logger.LogInformation("BH: revenus récupérés depuis cache avec succès {Year}", currentYear);
                return cached;
            }

            try
            {
                var revenuesArray = await _client.GetRevenuesMonthlyAsync(currentYear);

                List<RevenuesMonthlyResponse> revenues =
                    (revenuesArray ?? Array.Empty<RevenuesMonthlyResponse>()).ToList();

                var revenuesMonthly = new RevenuesMonthlyDto
                {
                    Year = currentYear,
                    Revenues = revenues.Any() ? revenues : null
                };

                _cache.Set(cacheKey, revenuesMonthly, CacheDuration);

                _logger.LogInformation("BH: récupération revenus terminée avec succès {Year}", currentYear);

                return revenuesMonthly;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: erreur lors récupération revenus {Year}", currentYear);
                throw;
            }
        }

        public async Task<RoomsBookedMonthlyDto> GetRoomsBookedMonthly(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_rooms_booked_{currentYear}";

            _logger.LogInformation("BH: tentative récupération rooms booked {Year}", currentYear);

            if (_cache.TryGetValue(cacheKey, out RoomsBookedMonthlyDto? cached) && cached != null)
            {
                _logger.LogInformation("BH: rooms booked récupérées depuis cache avec succès {Year}", currentYear);
                return cached;
            }

            try
            {
                var roomsArray = await _client.GetRoomsBookedMonthlyAsync(currentYear);

                List<RoomsBookedMonthlyResponse> rooms =
                    (roomsArray ?? Array.Empty<RoomsBookedMonthlyResponse>()).ToList();

                var roomsBookedMonthly = new RoomsBookedMonthlyDto
                {
                    Year = currentYear,
                    RoomsMonthly = rooms.Any() ? rooms : null
                };

                _cache.Set(cacheKey, roomsBookedMonthly, CacheDuration);

                _logger.LogInformation("BH: récupération rooms booked terminée avec succès {Year}", currentYear);

                return roomsBookedMonthly;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: erreur lors récupération rooms booked {Year}", currentYear);
                throw;
            }
        }

        public async Task<ExtrasSelectedMonthlyDto> GetExtrasSelectedMonthly(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_extras_selected_{currentYear}";

            _logger.LogInformation("BH: tentative récupération extras selected {Year}", currentYear);

            if (_cache.TryGetValue(cacheKey, out ExtrasSelectedMonthlyDto? cached) && cached != null)
            {
                _logger.LogInformation("BH: extras selected récupérés depuis cache avec succès {Year}", currentYear);
                return cached;
            }

            try
            {
                var extrasArray = await _client.GetExtrasSelectedMonthlyAsync(currentYear);

                List<ExtrasSelectedMonthlyResponse> extras =
                    (extrasArray ?? Array.Empty<ExtrasSelectedMonthlyResponse>()).ToList();

                var extrasSelectedMonthly = new ExtrasSelectedMonthlyDto
                {
                    Year = currentYear,
                    Extras = extras.Any() ? extras : null
                };

                _cache.Set(cacheKey, extrasSelectedMonthly, CacheDuration);

                _logger.LogInformation("BH: récupération extras selected terminée avec succès {Year}", currentYear);

                return extrasSelectedMonthly;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: erreur lors récupération extras selected {Year}", currentYear);
                throw;
            }
        }

        public async Task<AllAnalysesDto> GetAllAnalyses(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_all_{currentYear}";

            _logger.LogInformation("BH: tentative récupération all analyses {Year}", currentYear);

            if (_cache.TryGetValue(cacheKey, out AllAnalysesDto? cached) && cached != null)
            {
                _logger.LogInformation("BH: all analyses récupérées depuis cache avec succès {Year}", currentYear);
                return cached;
            }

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

                _logger.LogInformation("BH: récupération all analyses terminée avec succès {Year}", currentYear);

                return allAnalyses;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: erreur lors récupération all analyses {Year}", currentYear);
                throw;
            }
        }

        public async Task<ExtrasBookedMonthlyDto> GetExtrasBookedMonthly(int? year)
        {
            int currentYear = year ?? DateTime.Now.Year;
            var cacheKey = $"analyses_extras_booked_{currentYear}";

            _logger.LogInformation("BH: tentative récupération extras booked {Year}", currentYear);

            if (_cache.TryGetValue(cacheKey, out ExtrasBookedMonthlyDto? cached) && cached != null)
            {
                _logger.LogInformation("BH: extras booked récupérés depuis cache avec succès {Year}", currentYear);
                return cached;
            }

            try
            {
                var extrasArray = await _client.GetExtrasBookedMonthlyAsync(currentYear);

                List<ExtrasBookedMonthlyResponse> extras =
                    (extrasArray ?? Array.Empty<ExtrasBookedMonthlyResponse>()).ToList();

                var extrasBookedMonthly = new ExtrasBookedMonthlyDto
                {
                    Year = currentYear,
                    ExtrasMonthly = extras.Any() ? extras : null
                };

                _cache.Set(cacheKey, extrasBookedMonthly);

                _logger.LogInformation("BH: récupération extras booked terminée avec succès {Year}", currentYear);

                return extrasBookedMonthly;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BH: erreur lors récupération extras booked {Year}", currentYear);
                throw;
            }
        }
    }
}