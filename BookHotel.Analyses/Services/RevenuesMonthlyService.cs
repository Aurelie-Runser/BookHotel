using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.DTOs;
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

        public RevenuesMonthlyDto GetRevenuesMonthly(int year)
        {
            var revenues = _RevenuesMonthlyRepo.GetRevenuesMonthly(year)
                .ToList();

            var revenuMonthly = new RevenuesMonthlyDto
            {
                Year = year,
                Revenues = revenues
            };

            return revenuMonthly;
        }

    }
}

