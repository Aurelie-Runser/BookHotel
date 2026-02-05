using System.Runtime.Serialization;

namespace BookHotelApi.DTOs
{
    public class RevenuesMonthlyDto
    {
        public int Year { get; set; }

        public List<RevenueDto>? Revenues { get; set; } = new List<RevenueDto>();
    }

    public class RevenueDto
    {
        public int Month { get; set; }

        public decimal Revenue { get; set; }
    }
}

