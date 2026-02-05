using BookHotelAnalyses.Models;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.DTOs;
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

        public ExtrasSelectedMonthlyDto GetExtrasSelectedMonthly(int year)
        {
            var extras = _extrasSelectedMonthlyRepo.GetExtrasSelectedMonthly(year)
                .ToList();

            var extrasSelecteMonthly = new ExtrasSelectedMonthlyDto
            {
                Year = year,
                Extras = extras
            };

            return extrasSelecteMonthly;
        }

    }
}

