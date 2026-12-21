using MOVIE.Models;

namespace MOVIE.Data;

public interface IUserRepository
{
    User? FindByLogin(string login);
    User? FindById(int id);
    User Add(string login, string password, string displayName);
    void Update(User user);
}