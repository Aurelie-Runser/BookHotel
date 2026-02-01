using System.Security.Cryptography;
using BookHotelAnalyses.Data;
using BookHotelAnalyses.Init;
using BookHotelAnalyses.Middlewares;
using BookHotelAnalyses.SoapContracts;
using Microsoft.AspNetCore.Builder;
using SoapCore;
// using Prometheus;

namespace BookHotelAnalyses
{
    internal class Program
    {
        private static void Main(string[] args)
        {

            Console.Error.WriteLine("Analyses start");

            try
            {
                var builder = WebApplication.CreateBuilder(args);

                // --- Chargement des variables d'environnement ---
                var appConfig = AppConfiguration.LoadFromEnvironment();

                // --- Ajout des services ---
                builder.Services.AddAppServices(appConfig.ConnectionString, appConfig.GatewayUrl);

                // --- Build app ---
                var app = builder.Build();

                app.UseCors("AllowGateway");

                // app.UseHttpMetrics(); 

                // app.UseRateLimiter();
                
                app.MapHealthChecks("/health");

                if (app.Environment.IsDevelopment())
                {
                    app.UseSwagger();
                    app.UseSwaggerUI(setup =>
                    {
                        setup.SwaggerEndpoint("/swagger/v1/swagger.json", "Book Hotel - Analyses V1");
                    });
                }
                
                app.UseRouting();

                // app.UseAuthentication();
                // app.UseAuthorization();
                // app.UseUserExistenceMiddleware();
                app.UseExceptionMiddleware();

                // app.Use(async (context, next) =>
                // {
                //     if (context.Request.Path.StartsWithSegments("/metrics"))
                //     {
                //         var authHeader = context.Request.Headers["Authorization"].ToString();
                //         if (authHeader != "Bearer " + Environment.GetEnvironmentVariable("PROMETHEUS_KEY"))
                //         {
                //             context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                //             await context.Response.WriteAsync("Unauthorized");
                //             return;
                //         }
                //     }
                //     await next();
                // });
                // app.MapMetrics();


                app.UseEndpoints(endpoints =>
                {
                    endpoints.MapControllers();
                    endpoints.UseSoapEndpoint<IAnalysesService>(
                        "/AnalysesService.svc",
                        new SoapEncoderOptions(),
                        SoapSerializer.DataContractSerializer
                    );
                });


                app.Run();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("Analyses failed unexpectedly:");
                Console.Error.WriteLine(ex);

                Environment.Exit(1);
            }

        }
    }
}