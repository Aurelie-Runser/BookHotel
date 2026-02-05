using System.Runtime.Serialization;

namespace BookHotelAnalyses.DTOs
{
    [DataContract]
    public class RevenuesMonthlyDto
    {
        [DataMember]
        public int Year { get; set; }

        [DataMember]
        public List<RevenueDto>? Revenues { get; set; } = new List<RevenueDto>();
    }

    [DataContract]
    public class RevenueDto
    {
        [DataMember]
        public int Month { get; set; }

        [DataMember]
        public decimal Revenue { get; set; }
    }
}

