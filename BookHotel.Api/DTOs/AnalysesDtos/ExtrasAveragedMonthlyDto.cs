using System.Runtime.Serialization;
using ServiceReference;

namespace BookHotelApi.DTOs
{
    public class ExtrasSelectedMonthlyDto
    {
        public int Year { get; set; }

        public List<ExtrasSelectedMonthlyResponse>? Extras { get; set; } = new List<ExtrasSelectedMonthlyResponse>();
    }
}

