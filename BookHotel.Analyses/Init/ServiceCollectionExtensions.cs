using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Text;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Repository;
using BookHotelAnalyses.Services;
using BookHotelAnalyses.SoapContracts;
using BookHotelAnalyses.SoapServices;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using SoapCore;

namespace BookHotelAnalyses.Init
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAppServices(
            this IServiceCollection services,
            string connectionString,
            string corsUrlAuthorize
        )
        {
            // DbContext
            services.AddDbContext<BookHotelAnalysesContext>(options =>
                options.UseNpgsql(connectionString));

            // Dépendances métier (Repo & Services)
            services.AddScoped<RevenuesMonthlyRepo>();
            services.AddScoped<RevenuesMonthlyService>();

            services.AddScoped<RoomsBookedMonthlyRepo>();
            services.AddScoped<RoomsBookedMonthlyService>();

            services.AddScoped<ExtrasSelectedMonthlyRepo>();
            services.AddScoped<ExtrasSelectedMonthlyService>();

            services.AddScoped<ExtrasBookedMonthlyRepo>();
            services.AddScoped<ExtrasBookedMonthlyService>();

            services.AddScoped<IAnalysesService, AnalysesService>();

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowCors", policy =>
                {
                    policy.WithOrigins(corsUrlAuthorize)
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            services.AddHealthChecks();

            services.AddSoapCore();

            services.AddEndpointsApiExplorer();

            return services;
        }
    }
}
