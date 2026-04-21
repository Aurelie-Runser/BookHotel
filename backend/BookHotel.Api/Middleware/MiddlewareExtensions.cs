using BookHotelApi.Middleware;

namespace BookHotelApi.Middlewares
{
    public static class MiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionMiddleware>();
        }

        public static IApplicationBuilder UseUserExistenceMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<UserExistenceMiddleware>();
        }
    }
}
