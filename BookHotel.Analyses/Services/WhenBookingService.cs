using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace BookHotelAnalyses.Services
{
    public class WhenBookingService
    {
        private readonly WhenBookingRepo _whenBookingRepo;

        public WhenBookingService(WhenBookingRepo whenBookingRepo)
        {
            _whenBookingRepo = whenBookingRepo;
        }

        public WhenBookingDto GetWhenBooking(int year)
        {
            var roomsWeeks = _whenBookingRepo.GetWhenBooking(year)
                .ToList();

            var whenBooking = new WhenBookingDto
            {
                Year = year,
                RoomsWeeks = roomsWeeks
            };

            return whenBooking;
        }

    }
}

