using System.Runtime.Serialization;

namespace BookHotelAnalyses.Responses
{
    [DataContract]
    public class AllAnalysesResponse
    {
        [DataMember]
        public List<RevenuesMonthlyResponse>? Revenues { get; set; }

        [DataMember]
        public List<RoomsBookedMonthlyResponse>? RoomsBooked { get; set; }

        [DataMember]
        public List<ExtrasSelectedMonthlyResponse>? ExtrasSelected { get; set; }

        [DataMember]
        public List<ExtrasBookedMonthlyResponse>? ExtrasBooked { get; set; }
    }
}
