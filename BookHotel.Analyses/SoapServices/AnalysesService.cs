using BookHotelAnalyses.DTOs;
using BookHotelAnalyses.Services;
using BookHotelAnalyses.SoapContracts;

namespace BookHotelAnalyses.SoapServices
{
    public class AnalysesService : IAnalysesService
    {
        private readonly RevenuesMonthlyService _revenuesMonthlyService;
        private readonly RoomsBookedMonthlyService _roomsBookedMonthlyService;
        private readonly ExtrasSelectedMonthlyService _extrasSelectedMonthlyService;

        public AnalysesService(RevenuesMonthlyService RevenuesMonthlyService
            ,RoomsBookedMonthlyService roomsBookedMonthlyService
            ,ExtrasSelectedMonthlyService extrasSelectedMonthlyService
        )
        {
            _revenuesMonthlyService = RevenuesMonthlyService;
            _roomsBookedMonthlyService = roomsBookedMonthlyService;
            _extrasSelectedMonthlyService = extrasSelectedMonthlyService;
        }

        public RevenuesMonthlyDto GetRevenuesMonthly(int year)
        {
            var result = _revenuesMonthlyService.GetRevenuesMonthly(year);
            return result ?? new RevenuesMonthlyDto();
        }

        public RoomsBookedMonthlyDto GetRoomsBookedMonthly(int year)
        {
            var result = _roomsBookedMonthlyService.GetRoomsBookedMonthly(year);
            return result ?? new RoomsBookedMonthlyDto();
        }

        public ExtrasSelectedMonthlyDto GetExtrasSelectedMonthly(int year)
        {
            var result = _extrasSelectedMonthlyService.GetExtrasSelectedMonthly(year);
            return result ?? new ExtrasSelectedMonthlyDto();
        }

    }

}
