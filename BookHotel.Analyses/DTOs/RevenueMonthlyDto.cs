using BookHotelAnalyses.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace BookHotelAnalyses.DTOs
{
    [DataContract]
    public class RevenueMonthlyDto
    {
        [DataMember]
        public int Year { get; set; }

        [DataMember]
        public int Month { get; set; }

        [DataMember]
        public List<RoomRevenueDto>? Rooms { get; set; } = new List<RoomRevenueDto>();
    }

    [DataContract]
    public class RoomRevenueDto
    {
        [DataMember]
        public string RoomName { get; set; } = string.Empty;

        [DataMember]
        public decimal Revenue { get; set; }

        [DataMember]
        public int Days { get; set; } = 0;
    }
}

