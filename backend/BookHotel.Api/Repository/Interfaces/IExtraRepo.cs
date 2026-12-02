using BookHotelApi.Models;

namespace BookHotelApi.Repository.Interface
{
    public interface IExtraRepo
    {
        List<Extra>? GetExtras();

        Extra? GetExtraById(int extraId);

        bool IsSameNameExists(string extraName, int? extraId = null);

        void AddExtra(Extra extraAdd);

        void UpdateExtra(Extra extra);

        void UpdateExtras(List<Extra> extras);

        void DeleteExtra(Extra extra);

        bool IsExtrasValid(List<int>? extrasId);
    }
}