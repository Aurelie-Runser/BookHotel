using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.Responses;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace BookHotelAnalyses.Services
{
    public class ExtrasBookedMonthlyService
    {
        private readonly ExtrasBookedMonthlyRepo _extrasBookedMonthlyRepo;

        public ExtrasBookedMonthlyService(ExtrasBookedMonthlyRepo extrasBookedMonthlyRepo)
        {
            _extrasBookedMonthlyRepo = extrasBookedMonthlyRepo;
        }

        public List<ExtrasBookedMonthlyResponse>? GetExtrasBookedMonthly(int year)
        {
            var extrasBooked = _extrasBookedMonthlyRepo.GetExtrasBookedMonthly(year);

            return extrasBooked;
        }

    }
}
