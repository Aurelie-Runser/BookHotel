using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.Responses;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace BookHotelAnalyses.Services
{
    public class ExtrasSelectedMonthlyService
    {
        private readonly ExtrasSelectedMonthlyRepo _extrasSelectedMonthlyRepo;

        public ExtrasSelectedMonthlyService(ExtrasSelectedMonthlyRepo extrasSelectedMonthlyRepo)
        {
            _extrasSelectedMonthlyRepo = extrasSelectedMonthlyRepo;
        }

        public List<ExtrasSelectedMonthlyResponse> GetExtrasSelectedMonthly(int year)
        {
            var extrasSelected = _extrasSelectedMonthlyRepo.GetExtrasSelectedMonthly(year);

            return extrasSelected;
        }

    }
}

