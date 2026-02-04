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

        public WhenBookingDto GetWhenBooking(int year, int month)
        {
            var roomsBooked = _whenBookingRepo.GetWhenBooking(year, month)
                .ToList();

            var whenBooking = new WhenBookingDto
            {
                Year = year,
                Month = month,
                RoomsBooked = roomsBooked
            };

            return whenBooking;
        }

    }
}

