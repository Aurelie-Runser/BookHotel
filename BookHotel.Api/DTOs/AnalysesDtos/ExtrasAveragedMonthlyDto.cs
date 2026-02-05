using System.Runtime.Serialization;

namespace BookHotelApi.DTOs
{
    public class ExtrasSelectedMonthlyDto
    {
        public int Year { get; set; }

        public List<ExtrasSelectedDto>? Extras { get; set; } = new List<ExtrasSelectedDto>();
    }

    public class ExtrasSelectedDto
    {
        public int Month { get; set; }

        public int NbrSelected { get; set; }
    }
}

