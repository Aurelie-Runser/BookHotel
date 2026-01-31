using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BookHotelAnalyses.Data
{
    public class BookHotelAnalysesContextFactory : IDesignTimeDbContextFactory<BookHotelAnalysesContext>
    {
        public BookHotelAnalysesContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BookHotelAnalysesContext>();
            var connectionString = Environment.GetEnvironmentVariable("DEFAULT_CONNECTION");
            
            optionsBuilder.UseNpgsql(connectionString);

            return new BookHotelAnalysesContext(optionsBuilder.Options);
        }
    }
}