using BookHotelApi.Models;

namespace BookHotelApi.DTOs
{

    public static class AssociateMapper
    {
        public static List<Associate> ToAssociateEntity(List<int> extrasId, int bookingId)
        {
            if (extrasId == null || extrasId.Count == 0)
                return new List<Associate>();

            return extrasId
                .Select(extraId => new Associate
                {
                    AssociateBookingId = bookingId,
                    AssociateExtraId = extraId
                })
                .ToList();
        }
    }
}

