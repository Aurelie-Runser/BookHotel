using Stripe.Checkout;
using BookHotelApi.Models;
using BookHotelApi.Services;

public class FakeStripeService : IStripeService
{
    private readonly Dictionary<string, Session> _sessions = new();

    // Simule la création de session
    public Session CreateCheckoutSession(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate, int? userId = null)
    {
        string sessionId = Guid.NewGuid().ToString();

        var metadata = new Dictionary<string, string>
        {
            { "roomId", room.RoomId.ToString() },
            { "startDate", startDate.ToString("yyyy-MM-dd") },
            { "endDate", endDate.ToString("yyyy-MM-dd") }
        };

        if (extras != null && extras.Any())
            metadata["extrasId"] = string.Join(",", extras.Select(e => e.ExtraId));

        var session = new Session
        {
            Id = sessionId,
            PaymentStatus = "paid",
            Metadata = metadata
        };

        // Stocke la session pour GetSession
        _sessions[sessionId] = session;

        return session;
    }

    // Récupère la session stockée
    public Session GetSession(string sessionId)
    {
        if (_sessions.TryGetValue(sessionId, out var session))
            return session;

        throw new KeyNotFoundException("Session Stripe introuvable.");
    }

    public decimal CalculateTotal(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate)
    {
        int nights = endDate.DayNumber - startDate.DayNumber;
        if (nights <= 0) nights = 1;

        decimal total = room.RoomPrice * nights;
        if (extras != null) total += extras.Sum(e => (decimal)e.ExtraPrice);

        return total;
    }
}