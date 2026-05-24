using Stripe.Checkout;
using BookHotelApi.Models;
using BookHotelApi.Services;
using BookHotelApi.Services.Interface;
using BookHotelApi.Data;

public class FakeStripeService : IStripeService
{
    private readonly BookHotelApiContext _context;
    private readonly Dictionary<string, Session> _sessions = new();

    public FakeStripeService(BookHotelApiContext context)
    {
        _context = context;
    }

    public Session CreateCheckoutSession(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate, int? userId = null)
    {
        string sessionId = Guid.NewGuid().ToString();

        // Crée le booking en DB
        if (userId.HasValue)
        {
            var booking = new Booking
            {
                BookingStartDate = startDate,
                BookingEndDate = endDate,
                BookingUserId = userId.Value,
                BookingRoomId = room.RoomId,
                BookingStripeSessionId = sessionId,
                BookingPaymentStatus = "pending",
                BookingTotalPrice = CalculateTotal(room, extras, startDate, endDate)
            };
            _context.Bookings.Add(booking);
            _context.SaveChanges();

            if (extras != null)
            {
                foreach (var extra in extras)
                {
                    _context.Associates.Add(new Associate
                    {
                        AssociateBookingId = booking.BookingId,
                        AssociateExtraId = extra.ExtraId
                    });
                }
                _context.SaveChanges();
            }
        }

        var metadata = new Dictionary<string, string>
        {
            { "roomId", room.RoomId.ToString() },
            { "startDate", startDate.ToString("yyyy-MM-dd") },
            { "endDate", endDate.ToString("yyyy-MM-dd") },
            { "extrasId", extras != null ? string.Join(",", extras.Select(e => e.ExtraId)) : "" }
        };

        var session = new Session
        {
            Id = sessionId,
            PaymentStatus = "paid",
            Url = $"http://fake-stripe/checkout/{sessionId}",
            Metadata = metadata
        };

        _sessions[sessionId] = session; // <--- stocke en mémoire
        return session;
    }

    public Session GetSession(string sessionId)
    {
        if (_sessions.ContainsKey(sessionId))
            return _sessions[sessionId];

        throw new KeyNotFoundException("Session Stripe introuvable.");
    }

    public decimal CalculateTotal(Room room, List<Extra>? extras, DateOnly startDate, DateOnly endDate)
    {
        int nights = endDate.DayNumber - startDate.DayNumber;
        if (nights <= 0) nights = 1;

        decimal total = room.RoomPrice * nights;
        if (extras != null)
            total += extras.Sum(e => (decimal)e.ExtraPrice);

        return total;
    }
}