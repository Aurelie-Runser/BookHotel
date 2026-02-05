using BookHotelAnalyses.DTOs;
using BookHotelAnalyses.Services;
using BookHotelAnalyses.SoapContracts;

namespace BookHotelAnalyses.SoapServices
{
    public class AnalysesService : IAnalysesService
    {
        private readonly RevenuesMonthlyService _RevenuesMonthlyService;
        private readonly WhenBookingService _whenBookingService;

        public AnalysesService(RevenuesMonthlyService RevenuesMonthlyService
            ,WhenBookingService whenBookingService
        )
        {
            _RevenuesMonthlyService = RevenuesMonthlyService;
            _whenBookingService = whenBookingService;
        }

        public RevenuesMonthlyDto GetRevenuesMonthly(int year)
        {
            var result = _RevenuesMonthlyService.GetRevenuesMonthly(year);
            return result ?? new RevenuesMonthlyDto();
        }

        public WhenBookingDto GetWhenBooking(int year)
        {
            var result = _whenBookingService.GetWhenBooking(year);
            return result ?? new WhenBookingDto();
        }

    }

}
