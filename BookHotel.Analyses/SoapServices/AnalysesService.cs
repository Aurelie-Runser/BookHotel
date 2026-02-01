using BookHotelAnalyses.DTOs;
using BookHotelAnalyses.Services;
using BookHotelAnalyses.SoapContracts;

namespace BookHotelAnalyses.SoapServices
{
    public class AnalysesService : IAnalysesService
    {
        private readonly RevenueMonthlyService _revenueMonthlyService;

        public AnalysesService(RevenueMonthlyService revenueMonthlyService)
        {
            _revenueMonthlyService = revenueMonthlyService ?? throw new ArgumentNullException(nameof(revenueMonthlyService));
        }

        public List<RevenueMonthlyDto> GetRevenueMonthly(int year, int month)
        {
            var result = _revenueMonthlyService.GetRevenueMonthly(year, month);
            return result ?? new List<RevenueMonthlyDto>();
        }
    }

}
