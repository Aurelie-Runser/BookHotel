using System.Runtime.Serialization;

namespace BookHotelAnalyses.Responses
{
    [DataContract]
    public class RevenuesMonthlyResponse
    {
        [DataMember]
        public int Month { get; set; }

        [DataMember]
        public decimal Revenue { get; set; }
    }
}

