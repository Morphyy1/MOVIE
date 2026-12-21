using MOVIE.Data;
using MOVIE.Models;

namespace MOVIE.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ISessionService _session;

    public AuthService(IUserRepository users, ISessionService session)
    {
        _users = users;
        _session = session;
    }

    public User? Login(string login, string password)
    {
        var user = _users.FindByLogin(login);
        if (user is null || user.Password != password) return null;
        _session.SetUser(user.Id);
        return user;
    }

    public (User? user, string? error) Register(string login, string password, string confirm)
    {
        if (string.IsNullOrWhiteSpace(login)) return (null, "Введите логин");
        if (string.IsNullOrWhiteSpace(password)) return (null, "Введите пароль");
        if (password != confirm) return (null, "Пароли не совпадают");
        if (_users.FindByLogin(login) is not null) return (null, "Логин уже занят");

        var user = _users.Add(login, password, login);
        _session.SetUser(user.Id);
        return (user, null);
    }

    public void Logout() => _session.Clear();
}