using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.Responses;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace BookHotelAnalyses.Services
{
    public class RevenuesMonthlyService
    {
        private readonly RevenuesMonthlyRepo _RevenuesMonthlyRepo;

        public RevenuesMonthlyService(RevenuesMonthlyRepo RevenuesMonthlyRepo)
        {
            _RevenuesMonthlyRepo = RevenuesMonthlyRepo;
        }

        public List<RevenuesMonthlyResponse> GetRevenuesMonthly(int year)
        {
            var revenues = _RevenuesMonthlyRepo.GetRevenuesMonthly(year);
            return revenues;
        }

    }
}

