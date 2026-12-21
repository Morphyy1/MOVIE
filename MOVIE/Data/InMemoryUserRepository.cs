using MOVIE.Models;

namespace MOVIE.Data;

public class InMemoryUserRepository : IUserRepository
{
    private readonly List<User> _users = new();
    private int _nextId = 1;

    public InMemoryUserRepository()
    {
        var demo = MockData.DemoUser;
        _users.Add(demo);
        _nextId = demo.Id + 1;
    }

    public User? FindByLogin(string login) =>
        _users.FirstOrDefault(u => u.Login.Equals(login, StringComparison.OrdinalIgnoreCase));

    public User? FindById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Add(string login, string password, string displayName)
    {
        var user = new User
        {
            Id = _nextId++,
            Login = login,
            Password = password,
            DisplayName = displayName,
            RegisteredAt = DateTime.Now
        };
        _users.Add(user);
        return user;
    }

    public void Update(User user)
    {
        var idx = _users.FindIndex(u => u.Id == user.Id);
        if (idx >= 0) _users[idx] = user;
    }
}