using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.DTOs;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace BookHotelAnalyses.Services
{
    public class RevenueMonthlyService
    {
        private readonly RevenueMonthlyRepo _revenueMonthlyRepo;

        public RevenueMonthlyService(RevenueMonthlyRepo revenueMonthlyRepo)
        {
            _revenueMonthlyRepo = revenueMonthlyRepo;
        }

        public RevenueMonthlyDto GetRevenueMonthly(int year, int month)
        {
            var rooms = _revenueMonthlyRepo.GetRevenueMonthly(year, month)
                .Take(5)
                .ToList();

            var revenuMonthly = new RevenueMonthlyDto
            {
                Year = year,
                Month = month,
                Rooms = rooms
            };

            return revenuMonthly;
        }

    }
}

