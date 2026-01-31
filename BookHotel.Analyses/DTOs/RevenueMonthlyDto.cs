using BookHotelAnalyses.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace BookHotelAnalyses.DTOs
{
    public class RevenueMonthlyDto
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Revenue { get; set; }
    }
}

