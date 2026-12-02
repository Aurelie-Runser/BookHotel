using BookHotelApi.Models;

namespace BookHotelApi.Repository.Interface
{
    public interface IRoleRepo
    {
        List<string> GetRoles();

        int GetRoleIdByName(string roleName);
    }
}