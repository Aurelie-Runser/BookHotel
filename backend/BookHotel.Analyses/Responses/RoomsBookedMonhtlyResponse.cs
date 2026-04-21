using System.Runtime.Serialization;

namespace BookHotelAnalyses.Responses
{
    [DataContract]
    public class RoomsBookedMonthlyResponse
    {
        [DataMember]
        public string RoomName { get; set; } = string.Empty;

        [DataMember]
        public List<MonthOfRoomsBookedResponses> Months { get; set; } = new();
    }

    [DataContract]
    public class MonthOfRoomsBookedResponses
    {
        [DataMember]
        public int Month { get; set; }

        [DataMember]
        public int BookedDays { get; set; }
    }

}
