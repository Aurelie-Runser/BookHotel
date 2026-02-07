using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.Responses;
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

        public List<RoomsBookedMonthlyResponse> GetRoomsBookedMonthly(int year)
        {
            var roomsBooked = _roomsBookedMonthlyRepo.GetRoomsBookedMonthly(year);

            return roomsBooked;
        }

    }
}

