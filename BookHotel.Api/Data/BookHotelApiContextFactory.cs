using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookHotelApi.Data
{
    public class BookHotelApiContextFactory : IDesignTimeDbContextFactory<BookHotelApiContext>
    {
        public BookHotelApiContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BookHotelApiContext>();
            var connectionString = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION ");
            
            optionsBuilder.UseNpgsql(connectionString);

            return new BookHotelApiContext(optionsBuilder.Options);
        }
    }
}
