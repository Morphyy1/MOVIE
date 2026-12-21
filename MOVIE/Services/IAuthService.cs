using MOVIE.Models;

namespace MOVIE.Services;

public interface IAuthService
{
    User? Login(string login, string password);
    (User? user, string? error) Register(string login, string password, string confirm);
    void Logout();
}