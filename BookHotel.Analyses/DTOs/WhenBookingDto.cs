using BookHotelAnalyses.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace BookHotelAnalyses.DTOs
{
    [DataContract]
    public class WhenBookingDto
    {
        [DataMember]
        public int Year { get; set; }

        [DataMember]
        public List<RoomsWeeksDto>? RoomsWeeks { get; set; } = new List<RoomsWeeksDto>();
    }

    [DataContract]
    public class RoomsWeeksDto
    {
        [DataMember]
        public string RoomName { get; set; } = string.Empty;

        [DataMember]
        public List<WeekBookingDto>? Weeks { get; set; } = new List<WeekBookingDto>();
    }

    [DataContract]
    public class WeekBookingDto
    {
        [DataMember]
        public int IsoYear { get; set; } = 0;
        [DataMember]
        public int WeekNumber { get; set; } = 0;

        [DataMember]
        public int BookedDays { get; set; } = 0;
    }

}
