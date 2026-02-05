using System.Runtime.Serialization;

namespace BookHotelAnalyses.DTOs
{
    [DataContract]
    public class ExtrasSelectedMonthlyDto
    {
        [DataMember]
        public int Year { get; set; }

        [DataMember]
        public List<ExtrasSelectedDto>? Extras { get; set; } = new List<ExtrasSelectedDto>();
    }

    [DataContract]
    public class ExtrasSelectedDto
    {
        [DataMember]
        public int Month { get; set; }

        [DataMember]
        public int NbrSelected { get; set; }
    }
}

