using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace BookHotelAnalyses.Services
{
    public class RoomsBookedMonthlyService
    {
        private readonly RoomsBookedMonthlyRepo _roomsBookedMonthlyRepo;

        public RoomsBookedMonthlyService(RoomsBookedMonthlyRepo roomsBookedMonthlyRepo)
        {
            _roomsBookedMonthlyRepo = roomsBookedMonthlyRepo;
        }

        public RoomsBookedMonthlyDto GetRoomsBookedMonthly(int year)
        {
            var roomsMonthly = _roomsBookedMonthlyRepo.GetRoomsBookedMonthly(year)
                .ToList();

            var roomsBookedMonthly = new RoomsBookedMonthlyDto
            {
                Year = year,
                RoomsMonthly = roomsMonthly
            };

            return roomsBookedMonthly;
        }

    }
}

