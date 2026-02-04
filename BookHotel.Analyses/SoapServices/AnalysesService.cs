using BookHotelAnalyses.DTOs;
using BookHotelAnalyses.Services;
using BookHotelAnalyses.SoapContracts;

namespace BookHotelAnalyses.SoapServices
{
    public class AnalysesService : IAnalysesService
    {
        private readonly RevenueMonthlyService _revenueMonthlyService;
        private readonly WhenBookingService _whenBookingService;

        public AnalysesService(RevenueMonthlyService revenueMonthlyService
            ,WhenBookingService whenBookingService
        )
        {
            _revenueMonthlyService = revenueMonthlyService;
            _whenBookingService = whenBookingService;
        }

        public RevenueMonthlyDto GetRevenueMonthly(int year, int month)
        {
            var result = _revenueMonthlyService.GetRevenueMonthly(year, month);
            return result ?? new RevenueMonthlyDto();
        }

        public WhenBookingDto GetWhenBooking(int year, int month)
        {
            var result = _whenBookingService.GetWhenBooking(year, month);
            return result ?? new WhenBookingDto();
        }

    }

}
