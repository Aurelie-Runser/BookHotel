using Microsoft.EntityFrameworkCore;

namespace BookHotelAnalyses.Data
{
    public class BookHotelAnalysesContext : DbContext
    {
        public BookHotelAnalysesContext(DbContextOptions<BookHotelAnalysesContext> options)
            : base(options)
        {
        }
    }
}