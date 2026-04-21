using ServiceReference;

namespace BookHotelApi.DTOs
{
    public class AllAnalysesDto
    {
        public int Year { get; set; }

        public List<RevenuesMonthlyResponse>? Revenues { get; set; }

        public List<RoomsBookedMonthlyResponse>? RoomsBooked { get; set; }

        public List<ExtrasSelectedMonthlyResponse>? ExtrasSelected { get; set; }

        public List<ExtrasBookedMonthlyResponse>? ExtrasBooked { get; set; }
    }
}
