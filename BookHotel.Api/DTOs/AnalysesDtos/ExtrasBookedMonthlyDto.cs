using System.Runtime.Serialization;
using ServiceReference;

namespace BookHotelApi.DTOs
{
    public class ExtrasBookedMonthlyDto
    {
        public int Year { get; set; }

        public List<ExtrasBookedMonthlyResponse>? ExtrasMonthly { get; set; } = new List<ExtrasBookedMonthlyResponse>();
    }
}
