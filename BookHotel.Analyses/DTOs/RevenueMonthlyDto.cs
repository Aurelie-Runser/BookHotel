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
        public string RoomName { get; set; } = string.Empty;

        [DataMember]
        public decimal Revenue { get; set; }
    }
}

