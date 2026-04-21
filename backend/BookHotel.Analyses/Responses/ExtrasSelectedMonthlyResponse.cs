using System.Runtime.Serialization;

namespace BookHotelAnalyses.Responses
{
    [DataContract]
    public class ExtrasSelectedMonthlyResponse
    {
        [DataMember]
        public int Month { get; set; }

        [DataMember]
        public int NbrSelected { get; set; }
    }
}

