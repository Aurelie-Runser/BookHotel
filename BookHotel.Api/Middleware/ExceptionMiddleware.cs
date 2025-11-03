namespace BookHotelApi.Middlewares
{

    public class ExceptionMiddleware
    {

        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                var error = $"Not Found: {ex.Message}";
                Console.WriteLine(error);
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                await context.Response.WriteAsync(error);
            }
            catch (Exception ex)
            {
                var logger = context.RequestServices.GetService<ILogger>();
                logger?.LogError(ex, "Internal Server Error");
                var error = $"Internal Server Error: {ex.Message}";
                Console.WriteLine(error);
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync(error);
            }
        }
    }
}