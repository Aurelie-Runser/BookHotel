using BookHotelApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace BookHotelApi.DTOs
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
        public DateOnly? BookingStartDate { get; set; }

        [DataMember]
        public DateOnly? BookingEndDate { get; set; }
    }

}
