using BookHotelApi.Models;

namespace BookHotelApi.Services.Interface
{
    public interface IAssociateService
    {
        void AddAssociates(List<int> extrasId, int bookingId);

        void UpdateAssociates(List<int>? extrasId, int bookingId);
    }
}