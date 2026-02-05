using System.Runtime.Serialization;

namespace BookHotelAnalyses.DTOs
{
    [DataContract]
    public class RoomsBookedMonthlyDto
    {
        [DataMember]
        public int Year { get; set; }

        [DataMember]
        public List<RoomMonthlyDto>? RoomsMonthly { get; set; } = new List<RoomMonthlyDto>();
    }

    [DataContract]
    public class RoomMonthlyDto
    {
        [DataMember]
        public string RoomName { get; set; } = string.Empty;

        [DataMember]
        public List<MonthBookingDto> Months { get; set; } = new();
    }

    [DataContract]
    public class MonthBookingDto
    {
        [DataMember]
        public int Month { get; set; }

        [DataMember]
        public int BookedDays { get; set; }
    }

}
