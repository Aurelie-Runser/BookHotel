using BookHotelApi.Models;

namespace BookHotelApi.Repository.Interface
{
    public interface IAssociateRepo
    {
        List<Associate>? GetAssociatesByBookingId(int bookingId);

        void AddAssociates(List<Associate> associates);

        void UpdateAssociates();

        void DeleteAssociates(List<Associate> associates);
    }
}