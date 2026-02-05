using BookHotelApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace BookHotelApi.DTOs
{
    public class WhenBookingDto
    {
        public int Year { get; set; }

        public List<RoomsWeeksDto>? RoomsWeeks { get; set; } = new List<RoomsWeeksDto>();
    }

    public class RoomsWeeksDto
    {
        public string RoomName { get; set; } = string.Empty;

        public List<WeekBookingDto> Weeks { get; set; } = new List<WeekBookingDto>();
    }

    public class WeekBookingDto
    {
        public int WeekNumber { get; set; } = 0;
        public int BookedDays { get; set; } = 0;
    }

}
