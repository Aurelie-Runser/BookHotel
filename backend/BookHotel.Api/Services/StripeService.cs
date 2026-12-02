using Stripe;
using Stripe.Checkout;
using BookHotelApi.Models;
using BookHotelApi.Services.Interface;
using Microsoft.Extensions.Logging;

namespace BookHotelApi.Services
{
    public class StripeService : IStripeService
    {
        private readonly string _frontendUrl;
        private readonly ILogger<StripeService> _logger;

        public StripeService(ILogger<StripeService> logger)
        {
            StripeConfiguration.ApiKey = Environment.GetEnvironmentVariable("STRIPE_SECRET_KEY");
            _frontendUrl = Environment.GetEnvironmentVariable("FRONTEND_URL");
            _logger = logger;
        }

        public Session CreateCheckoutSession(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate, int? userId = null)
        {
            _logger.LogInformation("BH: Tentative création session Stripe pour chambre {RoomId} utilisateur {UserId}", room.RoomId, userId);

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
            var session = service.Create(options);
            _logger.LogInformation("BH: Session Stripe créée avec succès {SessionId} pour chambre {RoomId} utilisateur {UserId}", session.Id, room.RoomId, userId);
            return session;
        }

        public Session GetSession(string sessionId)
        {
            _logger.LogInformation("BH: Tentative récupération session Stripe {SessionId}", sessionId);
            var service = new SessionService();
            var session = service.Get(sessionId);
            _logger.LogInformation("BH: Récupération session Stripe réussie avec succès {SessionId}", sessionId);
            return session;
        }

        public decimal CalculateTotal(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate)
        {
            _logger.LogInformation("BH: Tentative calcul du total Stripe pour la chambre {RoomId}", room.RoomId);
            int nights = endDate.DayNumber - startDate.DayNumber;
            if (nights <= 0) nights = 1;

            decimal total = room.RoomPrice * nights;

            if (extras != null)
            {
                total += extras.Sum(e => (decimal)e.ExtraPrice);
            }

            _logger.LogInformation("BH: Calcul total Stripe réussi avec succès pour chambre {RoomId} montant {Total}", room.RoomId, total);
            return total;
        }
    }
}
