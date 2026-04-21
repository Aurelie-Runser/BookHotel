
using ServiceReference;

namespace BookHotelApi.DTOs
{
    public class RoomsBookedMonthlyDto
    {
        public int Year { get; set; }

        public List<RoomsBookedMonthlyResponse>? RoomsMonthly { get; set; } = new List<RoomsBookedMonthlyResponse>();
    }

}