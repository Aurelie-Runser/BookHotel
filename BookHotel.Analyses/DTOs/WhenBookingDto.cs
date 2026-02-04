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
        public int Month { get; set; }

        [DataMember]
        public List<RoomsBookedDto> RoomsBooked { get; set; } = new List<RoomsBookedDto>();
    }

    [DataContract]
    public class RoomsBookedDto
    {
        [DataMember]
        public string RoomName { get; set; } = string.Empty;

        [DataMember]
        public List<BookingsOfRoomsDto> BookingsDates { get; set; } = new List<BookingsOfRoomsDto>();
    }

    [DataContract]
    public class BookingsOfRoomsDto
    {
        [DataMember]
        public DateTime BookingStartDate { get; set; }

        [DataMember]
        public DateTime BookingEndDate { get; set; }
    }

}
