using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.DTOs;
using System.ComponentModel.DataAnnotations;

namespace BookHotelAnalyses.Services
{
    public class RevenueMonthlyService
    {
        private readonly RevenueMonthlyRepo _revenueMonthlyRepo;

        public RevenueMonthlyService(RevenueMonthlyRepo revenueMonthlyRepo)
        {
            _revenueMonthlyRepo = revenueMonthlyRepo;
        }

        public List<RevenueMonthlyDto> GetRevenueMonthly(int year, int month)
        {
            return _revenueMonthlyRepo.GetRevenueMonthly()
                .Where(r => r.Year == year && r.Month == month)
                .Take(5)
                .ToList();
        }

    }
}

