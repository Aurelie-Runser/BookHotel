using BookHotelApi.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace BookHotelApi.DTOs
{
    public class RevenueMonthlyDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public List<RoomRevenueDto>? Rooms { get; set; } = new List<RoomRevenueDto>();
    }

    public class RoomRevenueDto
    {
        public string RoomName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int Days { get; set; } = 0;
    }
}

