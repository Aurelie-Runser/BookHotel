using BookHotelApi.Models;

namespace BookHotelApi.Repository.Interface
{
    public interface IUserRepo
    {
        List<User>? GetUsers();

        User? GetUserById(int userId);

        User? GetUserByEmail(string userEmail);

        User AddUser(User userAdd);

        void UpdateUser();

        void DeleteUser(User user);
    }
}