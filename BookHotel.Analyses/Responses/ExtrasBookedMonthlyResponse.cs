using System.Runtime.Serialization;

namespace BookHotelAnalyses.Responses
{
    [DataContract]
    public class ExtrasBookedMonthlyResponse
    {
        [DataMember]
        public int ExtraId { get; set; }

        [DataMember]
        public string ExtraName { get; set; } = string.Empty;

        [DataMember]
        public List<MonthOfExtrasBookedResponse> Months { get; set; } = new();
    }

    [DataContract]
    public class MonthOfExtrasBookedResponse
    {
        [DataMember]
        public int Month { get; set; }

        [DataMember]
        public int SelectedCount { get; set; }
    }

}
