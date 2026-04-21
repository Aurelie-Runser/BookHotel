using System.Runtime.Serialization;
using ServiceReference;

namespace BookHotelApi.DTOs
{
    public class RevenuesMonthlyDto
    {
        public int Year { get; set; }

        public List<RevenuesMonthlyResponse>? Revenues { get; set; } = new List<RevenuesMonthlyResponse>();
    }
}

