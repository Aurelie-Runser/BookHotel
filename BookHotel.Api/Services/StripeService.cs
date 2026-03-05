using Stripe;
using Stripe.Checkout;
using BookHotelApi.Models;

namespace BookHotelApi.Services
{
    public class StripeService : IStripeService
    {
        private readonly string _frontendUrl;

        public StripeService()
        {
            StripeConfiguration.ApiKey = Environment.GetEnvironmentVariable("STRIPE_SECRET_KEY");
            _frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL")
                ?? Environment.GetEnvironmentVariable("CORS_URL_AUTHORIZE")
                ?? "http://localhost:5173";
        }

        public Session CreateCheckoutSession(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate, int? userId = null)
        {
            int nights = endDate.DayNumber - startDate.DayNumber;
            if (nights <= 0) nights = 1;

            var lineItems = new List<SessionLineItemOptions>
            {
                new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = "eur",
                        UnitAmountDecimal = room.RoomPrice * 100,
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = $"Chambre {room.RoomName}",
                            Description = $"{nights} nuit(s) du {startDate:dd/MM/yyyy} au {endDate:dd/MM/yyyy}"
                        }
                    },
                    Quantity = nights
                }
            };

            if (extras != null)
            {
                foreach (var extra in extras)
                {
                    lineItems.Add(new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "eur",
                            UnitAmountDecimal = (decimal)extra.ExtraPrice * 100,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = extra.ExtraName,
                                Description = extra.ExtraDescription
                            }
                        },
                        Quantity = 1
                    });
                }
            }

            var metadata = new Dictionary<string, string>
            {
                { "roomId", room.RoomId.ToString() },
                { "startDate", startDate.ToString("yyyy-MM-dd") },
                { "endDate", endDate.ToString("yyyy-MM-dd") }
            };

            if (extras != null && extras.Any())
                metadata["extrasId"] = string.Join(",", extras.Select(e => e.ExtraId));

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = lineItems,
                Mode = "payment",
                SuccessUrl = $"{_frontendUrl}/booking/success?session_id={{CHECKOUT_SESSION_ID}}",
                CancelUrl = $"{_frontendUrl}/rooms",
                Metadata = metadata
            };

            var service = new SessionService();
            return service.Create(options);
        }

        public Session GetSession(string sessionId)
        {
            var service = new SessionService();
            return service.Get(sessionId);
        }

        public decimal CalculateTotal(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate)
        {
            int nights = endDate.DayNumber - startDate.DayNumber;
            if (nights <= 0) nights = 1;

            decimal total = room.RoomPrice * nights;

            if (extras != null)
            {
                total += extras.Sum(e => (decimal)e.ExtraPrice);
            }

            return total;
        }
    }
}
