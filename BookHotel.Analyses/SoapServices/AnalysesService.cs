using BookHotelAnalyses.Responses;
using BookHotelAnalyses.Services;
using BookHotelAnalyses.SoapContracts;

namespace BookHotelAnalyses.SoapServices
{
    public class AnalysesService : IAnalysesService
    {
        private readonly RevenuesMonthlyService _revenuesMonthlyService;
        private readonly RoomsBookedMonthlyService _roomsBookedMonthlyService;
        private readonly ExtrasSelectedMonthlyService _extrasSelectedMonthlyService;
        private readonly ExtrasBookedMonthlyService _extrasBookedMonthlyService;

        public AnalysesService(RevenuesMonthlyService RevenuesMonthlyService
            ,RoomsBookedMonthlyService roomsBookedMonthlyService
            ,ExtrasSelectedMonthlyService extrasSelectedMonthlyService
            ,ExtrasBookedMonthlyService extrasBookedMonthlyService
        )
        {
            _revenuesMonthlyService = RevenuesMonthlyService;
            _roomsBookedMonthlyService = roomsBookedMonthlyService;
            _extrasSelectedMonthlyService = extrasSelectedMonthlyService;
            _extrasBookedMonthlyService = extrasBookedMonthlyService;
        }

        public List<RevenuesMonthlyResponse>? GetRevenuesMonthly(int year)
        {
            var result = _revenuesMonthlyService.GetRevenuesMonthly(year);
            return result ?? null;
        }

        public List<RoomsBookedMonthlyResponse>? GetRoomsBookedMonthly(int year)
        {
            var result = _roomsBookedMonthlyService.GetRoomsBookedMonthly(year);
            return result ?? null;
        }

        public List<ExtrasSelectedMonthlyResponse>? GetExtrasSelectedMonthly(int year)
        {
            var result = _extrasSelectedMonthlyService.GetExtrasSelectedMonthly(year);
            return result ?? null;
        }

        public List<ExtrasBookedMonthlyResponse>? GetExtrasBookedMonthly(int year)
        {
            var result = _extrasBookedMonthlyService.GetExtrasBookedMonthly(year);
            return result ?? null;
        }

        public AllAnalysesResponse GetAllAnalyses(int year)
        {
            return new AllAnalysesResponse
            {
                Revenues = _revenuesMonthlyService.GetRevenuesMonthly(year),
                RoomsBooked = _roomsBookedMonthlyService.GetRoomsBookedMonthly(year),
                ExtrasSelected = _extrasSelectedMonthlyService.GetExtrasSelectedMonthly(year),
                ExtrasBooked = _extrasBookedMonthlyService.GetExtrasBookedMonthly(year)
            };
        }

    }

}
