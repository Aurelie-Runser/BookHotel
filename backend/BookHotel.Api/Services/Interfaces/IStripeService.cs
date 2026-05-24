using BookHotelApi.Models;
using Stripe.Checkout;

namespace BookHotelApi.Services.Interface
{
    public interface IStripeService
    {
        Session CreateCheckoutSession(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate, int? userId = null);
        Session GetSession(string sessionId);
        decimal CalculateTotal(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate);
    }
}